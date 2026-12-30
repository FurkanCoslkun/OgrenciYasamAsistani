using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using DevExpress.XtraGrid.Views.Grid;

namespace OgrenciYasamAsistani;

public partial class FrmAnaSayfa
{
    private readonly System.Windows.Forms.Timer saat = new() { Interval = 15000 };
    private DateTime gosterilenGun;
    private CancellationTokenSource? dersYukleme;
    private CancellationTokenSource? calismaYukleme;
    private CancellationTokenSource? finansYukleme;
    private GunlukProgram? program;

    private void DersTablosunuHazirla()
    {
        var tablo = new GridView(grdBugun);
        grdBugun.MainView = tablo;
        BosAlan.Tablo(tablo);
        tablo.OptionsBehavior.Editable = false;
        tablo.OptionsBehavior.AutoPopulateColumns = false;
        tablo.OptionsView.ShowGroupPanel = false;
        tablo.OptionsView.ShowIndicator = false;
        tablo.OptionsCustomization.AllowFilter = false;
        tablo.OptionsCustomization.AllowSort = false;
        tablo.OptionsSelection.EnableAppearanceFocusedCell = false;
        tablo.OptionsSelection.EnableAppearanceFocusedRow = false;
        tablo.RowHeight = 28;
        tablo.Appearance.HeaderPanel.Font = AnaTema.Yazi(9, true);
        tablo.Appearance.Row.Font = AnaTema.Yazi(9);
        tablo.Appearance.Row.ForeColor = AnaTema.Metin;
        tablo.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.False;
        tablo.Columns.AddVisible(nameof(GununDersi.Saat), "Saat").Width = 126;
        tablo.Columns.AddVisible(nameof(GununDersi.Ders), "Ders").Width = 265;
        tablo.Columns.AddVisible(nameof(GununDersi.Derslik), "Derslik").Width = 114;
        tablo.Columns.AddVisible(nameof(GununDersi.Durum), "Durum").Width = 132;
        tablo.RowCellStyle += (_, e) =>
        {
            if (tablo.GetRow(e.RowHandle) is not GununDersi satir) return;
            if (satir.Durum == "Devam ediyor")
            {
                e.Appearance.BackColor = Color.FromArgb(223, 245, 234);
                e.Appearance.ForeColor = Color.FromArgb(18, 97, 66);
                e.Appearance.FontStyleDelta = FontStyle.Bold;
            }
            else if (satir.Durum == "Bitti") e.Appearance.ForeColor = Color.DimGray;
            else if (satir.Durum == "Sıradaki") e.Appearance.ForeColor = Color.FromArgb(158, 74, 0);
        };
    }

    private void YuklemeleriDurdur()
    {
        yukleme?.Cancel();
        dersYukleme?.Cancel();
        calismaYukleme?.Cancel();
        finansYukleme?.Cancel();
    }

    private Task GunuYenileAsync()
    {
        gosterilenGun = DateTime.Today;
        return Task.WhenAll(BugunkuGorevleriYukleAsync(), DersleriYukleAsync(), CalismalariYukleAsync(), FinansiYukleAsync());
    }

    private async Task FinansiYukleAsync()
    {
        finansYukleme?.Cancel();
        using var istek = new CancellationTokenSource();
        finansYukleme = istek;
        lstPlanlar.DataSource = null;
        lblFinans.Text = harcama.Text = "—";
        bakiyeDetay.Text = harcamaDetay.Text = gelir.Text = gider.Text = "";
        gelirCubugu.Goster(0, 0);
        giderCubugu.Goster(0, 0);
        try
        {
            var o = await ApiBaglantisi.Istemci.GetFromJsonAsync<FinansOzeti>("api/finans/ozet", istek.Token)
                ?? throw new JsonException();
            if (IsDisposed || istek.IsCancellationRequested) return;
            lblFinans.Text = FinansAlanlari.TL(o.ToplamBakiye);
            bakiyeDetay.Text = "Tüm hesaplar";
            harcama.Text = FinansAlanlari.TL(o.GunlukGider);
            harcamaDetay.Text = $"Bu ay {FinansAlanlari.TL(o.AylikGider)}";
            gelir.Text = $"Gelir     {FinansAlanlari.TL(o.AylikGelir)}";
            gider.Text = $"Gider    {FinansAlanlari.TL(o.AylikGider)}";
            // İki çubuk aynı ölçekte çizilir, transferler toplamları değiştirmez.
            var ustSinir = Math.Max(o.AylikGelir, o.AylikGider);
            gelirCubugu.Goster(o.AylikGelir, ustSinir);
            giderCubugu.Goster(o.AylikGider, ustSinir);

            if (o.Butceler is null || o.Birikimler is null)
            {
                lstPlanlar.DataSource = new[] { "Bütçeleri görmek için API'yi güncelleyip yeniden başlat." };
                return;
            }
            var genel = o.Butceler.FirstOrDefault(b => b.GelirGiderKategoriId == null);
            var anaOzet = genel == null ? "Bu ay için genel bütçe belirlenmedi."
                : (genel.Yuzde >= 80 ? "Uyarı · " : "") + genel.Ozet;
            var satirlar = new List<string> { anaOzet };
            satirlar.AddRange(o.Butceler.Where(b => b.GelirGiderKategoriId != null && b.Yuzde >= 80)
                .OrderByDescending(b => b.Yuzde).Select(b => $"Uyarı · {b.Ozet}"));
            satirlar.AddRange(o.Birikimler.Select(h => h.Ozet));
            lstPlanlar.DataSource = satirlar;
            lstPlanlar.SelectedIndex = -1;
        }
        catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException or JsonException)
        {
            if (!IsDisposed && !istek.IsCancellationRequested)
                bakiyeDetay.Text = "Finans özeti alınamadı.";
        }
        finally
        {
            if (finansYukleme == istek) finansYukleme = null;
        }
    }

    private async Task CalismalariYukleAsync()
    {
        calismaYukleme?.Cancel();
        using var istek = new CancellationTokenSource();
        calismaYukleme = istek;
        lblCalisma.Text = "—";
        haftaOzeti.Text = "";
        calismaCubugu.Goster(0, 0);
        try
        {
            var dersler = await ApiBaglantisi.Istemci.GetFromJsonAsync<List<HaftalikCalisma>>(
                CalismaOzeti.Adres(gosterilenGun), istek.Token) ?? throw new JsonException();
            if (IsDisposed || istek.IsCancellationRequested) return;
            lblCalisma.Text = CalismaOzeti.Sure(dersler.Sum(d => d.GunSaniye));
            long hedef = dersler.Sum(d => d.HedefDakika * 60L);
            long ilerleme = dersler.Sum(d => Math.Min(d.HaftaSaniye, d.HedefDakika * 60L));
            haftaOzeti.Text = $"Hafta {CalismaOzeti.Sure(dersler.Sum(d => d.HaftaSaniye))} · " +
                (hedef == 0 ? "Hedef yok" : $"Hedef {CalismaOzeti.Sure(hedef)} · %{CalismaOzeti.Yuzde(ilerleme, hedef)}");
            calismaCubugu.Goster(ilerleme, hedef);
        }
        catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException or JsonException)
        {
            if (!IsDisposed && !istek.IsCancellationRequested)
                haftaOzeti.Text = "Çalışma özeti alınamadı.";
        }
        finally
        {
            if (calismaYukleme == istek) calismaYukleme = null;
        }
    }

    private async Task DersleriYukleAsync()
    {
        dersYukleme?.Cancel();
        using var istek = new CancellationTokenSource();
        dersYukleme = istek;
        program = null;
        grdBugun.DataSource = null;
        lblDersOzeti.Text = "Dersler yükleniyor…";
        lblSiradaki.Text = "";
        try
        {
            var sonuc = await ApiBaglantisi.Istemci.GetFromJsonAsync<GunlukProgram>(
                $"api/dersprogrami/gunluk?tarih={gosterilenGun:yyyy-MM-dd}", istek.Token);
            if (IsDisposed || istek.IsCancellationRequested) return;
            if (sonuc?.Dersler == null) throw new JsonException();
            program = sonuc;
            lblDersOzeti.Text = sonuc.DonemAdi == null ? "Aktif dönem seçilmedi"
                : $"Bugünkü dersler ({sonuc.Dersler.Count})   ·   {sonuc.DonemAdi}";
            SaatleriGuncelle(TimeOnly.FromDateTime(DateTime.Now));
        }
        catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException or JsonException)
        {
            if (!IsDisposed && !istek.IsCancellationRequested)
            {
                lblDersOzeti.Text = "Ders programı yüklenemedi";
                lblSiradaki.Text = OkulApi.HataMesaji(hata);
            }
        }
        finally
        {
            if (dersYukleme == istek) dersYukleme = null;
        }
    }

    private void SaatleriGuncelle(TimeOnly simdi)
    {
        if (program == null) return;
        // Saati yerel olarak karşılaştırırız. Her kontrolde API'ye istek gitmez.
        var siradaki = program.Dersler.FirstOrDefault(d => d.BaslangicSaati > simdi);
        var satirlar = program.Dersler.Select(d => new GununDersi(d.Saat, d.DersAdi, d.Derslik ?? "—",
            simdi >= d.BitisSaati ? "Bitti" : simdi >= d.BaslangicSaati ? "Devam ediyor"
            : d == siradaki ? "Sıradaki" : "Planlandı")).ToList();
        if (grdBugun.DataSource is not List<GununDersi> onceki || !onceki.SequenceEqual(satirlar))
            grdBugun.DataSource = satirlar;

        if (program.DonemAdi == null)
            lblSiradaki.Text = "Dönemler ekranında bir dönem seçip Aktif Yap'a bas.";
        else if (siradaki != null)
            lblSiradaki.Text = $"Sıradaki ders   ·   {siradaki.BaslangicSaati:HH:mm}   {siradaki.DersAdi}"
                + (siradaki.Derslik == null ? "" : $"   ·   {siradaki.Derslik}");
        else if (satirlar.Count == 0) lblSiradaki.Text = "Haftanın tamamını Ders Programı ekranında görebilirsin.";
        else lblSiradaki.Text = simdi < program.Dersler.Last().BitisSaati
            ? "Günün son dersi devam ediyor." : "Bugünün dersleri bitti.";
    }

    private record GunlukProgram(string? DonemAdi, List<ProgramSatiri> Dersler);
    private record GununDersi(string Saat, string Ders, string Derslik, string Durum);
}
