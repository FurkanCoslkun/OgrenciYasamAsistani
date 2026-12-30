using System.Diagnostics;
using DevExpress.XtraEditors;

namespace OgrenciYasamAsistani;

public partial class FrmCalismaTakibi : Form
{
    private const string Adres = "api/calismalar";
    private readonly Stopwatch kronometre = new();
    private readonly System.Windows.Forms.Timer saat = new() { Interval = 250 };
    private DateOnly? baslangicGunu;
    private int? duzenlenenId;
    private CalismaSatiri? Secili => lstKayitlar.SelectedItem as CalismaSatiri;
    internal bool KaydedilmemisSure => baslangicGunu.HasValue;

    public FrmCalismaTakibi()
    {
        InitializeComponent();
        lstKayitlar.DisplayMember = nameof(CalismaSatiri.Ozet);
        lstKayitlar.SelectedIndexChanged += (_, _) => DugmeleriAyarla();
        cmbDers.EditValueChanged += async (_, _) =>
        {
            if (Enabled && Visible) await OkulApi.Calistir(this, lblDurum, () => KayitlariYukle());
        };
        VisibleChanged += async (_, _) =>
        {
            // Sayfa gizlendiğinde sadece ekran yenilemesi durur. Stopwatch süreyi ölçmeye devam eder.
            saat.Enabled = Visible && kronometre.IsRunning;
            if (!Visible) return;
            SureyiGoster();
            if (!KaydedilmemisSure && !duzenlenenId.HasValue) await Yenile();
        };
        Disposed += (_, _) => saat.Dispose();
        saat.Tick += (_, _) =>
        {
            if (kronometre.Elapsed.TotalDays >= 1) Durdur();
            else SureyiGoster();
        };
        btnYenile.Click += async (_, _) => await Yenile();
        btnBaslat.Click += (_, _) =>
        {
            baslangicGunu ??= DateOnly.FromDateTime(DateTime.Today);
            kronometre.Start();
            saat.Start();
            lblDurum.Text = "Süre ölçülüyor. Başka bir sayfaya geçebilirsin.";
            DugmeleriAyarla();
        };
        btnDurdur.Click += (_, _) => Durdur();
        btnSifirla.Click += (_, _) =>
        {
            if (XtraMessageBox.Show(this, "Kaydedilmemiş süre sıfırlansın mı?", "Kronometre",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            Sifirla();
            lblDurum.Text = "Kronometre sıfırlandı.";
        };
        btnKaydet.Click += async (_, _) =>
        {
            if (baslangicGunu is DateOnly gun && !kronometre.IsRunning)
                await Kaydet(gun, Math.Min(86400, (int)kronometre.Elapsed.TotalSeconds), true);
        };
        btnElle.Click += async (_, _) =>
        {
            int saniye = (int)(numSaat.Value * 3600 + numDakika.Value * 60 + numSaniye.Value);
            await Kaydet(DateOnly.FromDateTime(dtTarih.Value), saniye, false);
        };
        btnDuzenle.Click += (_, _) =>
        {
            if (Secili is not { } kayit) return;
            duzenlenenId = kayit.CalismaKaydiId;
            dtTarih.Value = kayit.Tarih.ToDateTime(TimeOnly.MinValue);
            numSaat.Value = kayit.SureSaniye / 3600;
            numDakika.Value = kayit.SureSaniye / 60 % 60;
            numSaniye.Value = kayit.SureSaniye % 60;
            DugmeleriAyarla();
        };
        btnVazgec.Click += (_, _) => GirisiTemizle();
        btnSil.Click += async (_, _) =>
        {
            if (Secili is not { } kayit || !OkulApi.Onayla(this, kayit.Ozet)) return;
            await OkulApi.Calistir(this, lblDurum, async () =>
            {
                await OkulApi.Sil($"{Adres}/{kayit.CalismaKaydiId}");
                if (!IsDisposed) await KayitlariYukle("Çalışma silindi.");
            });
        };
        DugmeleriAyarla();
    }

    private void DugmeleriAyarla()
    {
        bool dersVar = cmbDers.EditValue is int;
        bool duzenle = duzenlenenId.HasValue;
        bool bos = !KaydedilmemisSure && !duzenle;
        cmbDers.Enabled = btnYenile.Enabled = lstKayitlar.Enabled = bos;
        btnBaslat.Enabled = dersVar && !duzenle && !kronometre.IsRunning && kronometre.Elapsed.TotalDays < 1;
        btnBaslat.Text = KaydedilmemisSure && !kronometre.IsRunning ? "Devam et" : "Başlat";
        btnDurdur.Enabled = kronometre.IsRunning;
        btnSifirla.Enabled = KaydedilmemisSure;
        btnKaydet.Enabled = KaydedilmemisSure && !kronometre.IsRunning && kronometre.Elapsed.TotalSeconds >= 1;
        btnDuzenle.Enabled = btnSil.Enabled = bos && Secili != null;
        btnElle.Enabled = dtTarih.Enabled = numSaat.Enabled = numDakika.Enabled =
            numSaniye.Enabled = dersVar && !KaydedilmemisSure;
        btnVazgec.Visible = duzenle;
        btnElle.Text = duzenle ? "Güncelle" : "Süre ekle";
        lblElle.Text = duzenle ? "Kaydı düzenle" : "Elle süre gir";
    }

    private void SureyiGoster()
    {
        int sn = Math.Min(86400, (int)kronometre.Elapsed.TotalSeconds);
        lblSure.Text = $"{sn / 3600:00}:{sn / 60 % 60:00}:{sn % 60:00}";
    }

    private void Durdur()
    {
        kronometre.Stop();
        saat.Stop();
        SureyiGoster();
        DugmeleriAyarla();
        lblDurum.Text = btnKaydet.Enabled ? $"Süre durduruldu. Kayıt tarihi {baslangicGunu:dd.MM.yyyy}."
            : "Kaydetmek için en az bir saniye çalış.";
    }

    private void Sifirla()
    {
        saat.Stop();
        kronometre.Reset();
        baslangicGunu = null;
        SureyiGoster();
        DugmeleriAyarla();
    }

    private void GirisiTemizle()
    {
        duzenlenenId = null;
        dtTarih.Value = DateTime.Today;
        numSaat.Value = numDakika.Value = numSaniye.Value = 0;
        DugmeleriAyarla();
    }

    private Task Yenile() => OkulApi.Calistir(this, lblDurum, async () =>
    {
        var dersler = await OkulApi.Liste<DersListesiSatiri>("api/dersler");
        if (IsDisposed) return;
        var ders = dersler.FirstOrDefault(d => Equals(d.DersId, cmbDers.EditValue)) ?? dersler.FirstOrDefault();
        cmbDers.Properties.DataSource = dersler;
        cmbDers.EditValue = ders?.DersId;
        await KayitlariYukle();
    });

    private async Task KayitlariYukle(string? mesaj = null)
    {
        lstKayitlar.DataSource = null;
        DugmeleriAyarla();
        if (cmbDers.EditValue is not int dersId)
        {
            lblDurum.Text = "Önce Dersler ekranından bir ders ekle.";
            return;
        }
        var kayitlar = await OkulApi.Liste<CalismaSatiri>($"{Adres}?dersId={dersId}");
        if (IsDisposed) return;
        lstKayitlar.DataSource = kayitlar;
        DugmeleriAyarla();
        lblDurum.Text = mesaj ?? $"{kayitlar.Count} çalışma   ·   Toplam {CalismaOzeti.Sure(kayitlar.Sum(k => (long)k.SureSaniye))}";
    }

    private async Task Kaydet(DateOnly tarih, int sureSaniye, bool olculdu)
    {
        if (cmbDers.EditValue is not int dersId) return;
        if (tarih > DateOnly.FromDateTime(DateTime.Today))
        {
            lblDurum.Text = "Çalışma için bugünü veya geçmiş bir tarihi seç.";
            dtTarih.Focus();
            return;
        }
        if (sureSaniye is < 1 or > 86400)
        {
            lblDurum.Text = "Çalışma süresi 1 saniye ile 24 saat arasında olmalı.";
            numSaat.Focus();
            return;
        }
        await OkulApi.Calistir(this, lblDurum, async () =>
        {
            await OkulApi.Kaydet(Adres, duzenlenenId, new { dersId, tarih, sureSaniye });
            if (IsDisposed) return;
            // API başarısız olursa ölçülen süreyi kaybetmeyiz.
            if (olculdu) Sifirla();
            else GirisiTemizle();
            await KayitlariYukle($"{CalismaOzeti.Sure(sureSaniye)} kaydedildi.");
        });
    }
}
