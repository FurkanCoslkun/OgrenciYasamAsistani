using DevExpress.XtraEditors;
using DevExpress.XtraPrinting.Preview;
using DevExpress.XtraReports.UI;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace OgrenciYasamAsistani;

public sealed class FrmRaporlar : Form
{
    private readonly DateEdit tarih = new() { Width = 116, DateTime = DateTime.Today };
    private readonly SimpleButton olustur = new() { Text = "Rapor oluştur", Width = 115 };
    private readonly SimpleButton pdf = new() { Text = "PDF kaydet", Width = 105, Enabled = false };
    private readonly SimpleButton yazdir = new() { Text = "Yazdır", Width = 80, Enabled = false };
    private readonly SimpleButton eposta = new() { Text = "E-posta ile paylaş", Width = 132, Enabled = false };
    private readonly LabelControl bilgi = new() { AutoSizeMode = LabelAutoSizeMode.None, Dock = DockStyle.Top, Height = 34 };
    private readonly DocumentViewer onizleme = new() { Dock = DockStyle.Fill };
    private readonly Panel bosOnizleme = BosAlan.PanelOlustur("\uE9D2", "Rapor önizlemesi",
        "Rapor türünü seçip Rapor oluştur’a bas. Hazır olduğunda PDF olarak kaydedebilirsin.");
    private enum RaporTuru { Plan, Calisma, Devamsizlik, Butce, Birikim }
    private readonly ComboBoxEdit tur = new() { Width = 168 };
    private RaporTuru Secim => (RaporTuru)tur.SelectedIndex;
    private XtraReport? rapor;
    private string donem = "";
    private string dosyaAdi = "";
    private CancellationTokenSource? yukleme;
    private DateOnly pazartesi;

    public FrmRaporlar()
    {
        Text = "Raporlar";
        Padding = new Padding(16);
        tur.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        tur.Properties.Items.AddRange(new[] {
            "Haftalık plan", "Haftalık çalışma", "Devamsızlık", "Aylık bütçe", "Birikim hedefleri"
        });
        tur.SelectedIndex = 0;
        tarih.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
        tarih.Properties.MaxValue = new DateTime(9999, 12, 26);
        var araclar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
        olustur.Name = "btnOlustur";
        eposta.Name = "btnPaylas";
        araclar.BackColor = Color.White;
        araclar.Padding = new Padding(8);
        foreach (var tus in new[] { olustur, pdf, yazdir, eposta })
            tus.Height = 31;
        tur.Margin = tarih.Margin = new Padding(4, 8, 6, 4);
        araclar.Controls.AddRange(new Control[] { tur, tarih, olustur, pdf, yazdir, eposta });
        Controls.Add(bosOnizleme);
        Controls.Add(onizleme);
        Controls.Add(bilgi);
        Controls.Add(araclar);

        tur.SelectedIndexChanged += (_, _) => SecimiGoster();
        tarih.EditValueChanged += (_, _) => SecimiGoster();
        VisibleChanged += (_, _) => SecimiGoster();
        olustur.Click += async (_, _) => await OlusturAsync();
        pdf.Click += (_, _) => CiktiAl(true);
        yazdir.Click += (_, _) => CiktiAl(false);
        eposta.Click += (_, _) => RaporPaylas();
        Disposed += (_, _) => { yukleme?.Cancel(); rapor?.Dispose(); };
        SecimiGoster();
    }

    private void SecimiGoster()
    {
        // Hafta veya sayfa değişince eski çıktının kullanılmasını önleriz.
        yukleme?.Cancel();
        onizleme.DocumentSource = null;
        onizleme.Visible = false;
        bosOnizleme.Visible = true;
        rapor?.Dispose();
        rapor = null;
        pdf.Enabled = yazdir.Enabled = eposta.Enabled = false;
        var gun = DateOnly.FromDateTime(tarih.DateTime);
        pazartesi = gun.AddDays(-(((int)gun.DayOfWeek + 6) % 7));
        tarih.Visible = Secim is RaporTuru.Plan or RaporTuru.Calisma or RaporTuru.Butce;
        donem = Secim switch
        {
            RaporTuru.Butce => gun.ToString("MMMM yyyy", RaporIcerikleri.Turkce),
            RaporTuru.Devamsizlik or RaporTuru.Birikim => $"Güncel durum • {DateTime.Today:dd.MM.yyyy}",
            _ => $"{pazartesi:dd.MM.yyyy} – {pazartesi.AddDays(6):dd.MM.yyyy}"
        };
        bilgi.Text = donem;
    }

    // Tüm raporlar giriş yapan öğrencinin API oturumunu kullanır.
    private static async Task<List<T>> Oku<T>(string adres, CancellationToken iptal) =>
        await ApiBaglantisi.Istemci.GetFromJsonAsync<List<T>>(adres, iptal) ?? throw new JsonException();

    private async Task<(XtraReport Rapor, string Dosya, string Bilgi)> HazirlaAsync(CancellationToken iptal)
    {
        var gun = tarih.DateTime;
        switch (Secim)
        {
            case RaporTuru.Plan:
                var hafta = pazartesi.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                var liste = await Oku<HaftalikGorevSatiri>($"api/gorevler/haftalik?pazartesi={hafta}", iptal);
                return (new HaftalikPlanRaporu(pazartesi, liste), $"Haftalik-Plan-{hafta}",
                    liste.Count == 0 ? "Bu hafta için görev yok." : $"{liste.Count} görev tarihi listelendi.");
            case RaporTuru.Calisma:
                var calisma = await Oku<HaftalikCalisma>(CalismaOzeti.Adres(gun), iptal);
                return (RaporIcerikleri.Calisma(calisma, donem), $"Calisma-{pazartesi:yyyy-MM-dd}", $"{calisma.Count} ders");
            case RaporTuru.Devamsizlik:
                var dersler = await Oku<DevamsizlikOzeti>("api/devamsizlik/ozet", iptal);
                return (RaporIcerikleri.Devamsizlik(dersler, donem), $"Devamsizlik-{DateTime.Today:yyyy-MM-dd}", $"{dersler.Count} ders");
            case RaporTuru.Butce:
                var ilk = new DateTime(gun.Year, gun.Month, 1);
                var son = ilk.AddDays(DateTime.DaysInMonth(gun.Year, gun.Month) - 1);
                var butceler = await Oku<ButceSatiri>($"api/finans/butceler?yil={gun.Year}&ay={gun.Month}", iptal);
                var islemler = await Oku<IslemSatiri>(FormattableString.Invariant(
                    $"api/finans/islemler?baslangic={ilk:yyyy-MM-dd}&bitis={son:yyyy-MM-dd}"), iptal);
                return (RaporIcerikleri.Butce(butceler, islemler, donem), $"Butce-{gun:yyyy-MM}", $"{butceler.Count} bütçe");
            case RaporTuru.Birikim:
                var hedefler = await Oku<BirikimSatiri>("api/finans/birikimler", iptal);
                return (RaporIcerikleri.Birikim(hedefler, donem), $"Birikim-{DateTime.Today:yyyy-MM-dd}", $"{hedefler.Count} hedef");
            default:
                throw new InvalidOperationException("Rapor türü seçilmedi.");
        }
    }

    private async Task OlusturAsync()
    {
        SecimiGoster();
        using var istek = new CancellationTokenSource();
        yukleme = istek;
        tur.Enabled = olustur.Enabled = tarih.Enabled = false;
        bilgi.Text = "Rapor yükleniyor…";
        try
        {
            var sonuc = await HazirlaAsync(istek.Token);
            if (istek.IsCancellationRequested)
            {
                sonuc.Rapor.Dispose();
                return;
            }
            rapor = sonuc.Rapor;
            dosyaAdi = sonuc.Dosya;
            rapor.CreateDocument();
            onizleme.DocumentSource = rapor;
            bosOnizleme.Visible = false;
            onizleme.Visible = true;
            pdf.Enabled = yazdir.Enabled = eposta.Enabled = true;
            bilgi.Text = $"{donem}    •    {sonuc.Bilgi}";
        }
        catch (OperationCanceledException) when (istek.IsCancellationRequested) { }
        catch (Exception hata) when (hata is HttpRequestException or OperationCanceledException or JsonException)
        {
            if (!IsDisposed && !istek.IsCancellationRequested) bilgi.Text = OkulApi.HataMesaji(hata);
        }
        catch (Exception)
        {
            if (!IsDisposed) bilgi.Text = "Rapor hazırlanamadı. Rapor türünü ve tarihi kontrol edip tekrar dene.";
        }
        finally
        {
            yukleme = null;
            if (!IsDisposed) tur.Enabled = olustur.Enabled = tarih.Enabled = true;
        }
    }

    private void RaporPaylas()
    {
        if (rapor == null) return;
        try
        {
            // Önizlemedeki raporu kullanırız. Diskte geçici bir PDF bırakmayız.
            using var pdfAkisi = new MemoryStream();
            rapor.ExportToPdf(pdfAkisi);
            using var pencere = new FrmRaporPaylas(tur.Text + " – " + donem, dosyaAdi + ".pdf", pdfAkisi.ToArray());
            if (pencere.ShowDialog(this) == DialogResult.OK)
                bilgi.Text = "E-posta gönderim için kabul edildi.";
        }
        catch (Exception)
        {
            XtraMessageBox.Show(this, "Paylaşım hazırlanamadı. Raporu yeniden oluşturup tekrar dene.",
                "Rapor paylaşımı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void CiktiAl(bool pdfKaydet)
    {
        if (rapor == null) return;
        try
        {
            if (!pdfKaydet)
            {
                using var arac = new ReportPrintTool(rapor);
                arac.PrintDialog();
                return;
            }
            using var dosya = new SaveFileDialog {
                Filter = "PDF belgesi (*.pdf)|*.pdf", FileName = dosyaAdi + ".pdf"
            };
            if (dosya.ShowDialog(this) != DialogResult.OK) return;
            rapor.ExportToPdf(dosya.FileName);
            bilgi.Text = "PDF kaydedildi. " + dosya.FileName;
        }
        catch (Exception)
        {
            var mesaj = pdfKaydet ? "PDF kaydedilemedi. Dosya açıksa kapat veya başka bir klasör seç."
                : "Yazdırma başlatılamadı. Yazıcı bağlantısını kontrol et.";
            XtraMessageBox.Show(this, mesaj, "Çıktı alınamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
