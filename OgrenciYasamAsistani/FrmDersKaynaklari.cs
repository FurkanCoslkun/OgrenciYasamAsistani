using System.ComponentModel;
using System.Diagnostics;
using System.IO;

namespace OgrenciYasamAsistani;

public partial class FrmDersKaynaklari : Form
{
    private const string Adres = "api/derskaynaklari";
    private int? duzenlenenId;
    private KaynakSatiri? Secili => lstKaynaklar.SelectedItem as KaynakSatiri;

    public FrmDersKaynaklari()
    {
        InitializeComponent();
        secTur.Properties.Items.AddRange(new[] { "Not", "PDF", "Video", "Web" });
        secTur.SelectedIndexChanged += (_, _) =>
        {
            btnDosya.Visible = secTur.Text == "PDF";
            lblIcerik.Text = secTur.Text switch
            {
                "PDF" => "PDF bağlantısı veya bilgisayardaki dosya yolu",
                "Not" => "Not",
                _ => "Bağlantı (https://…)"
            };
        };
        secTur.SelectedIndex = 0;
        lstKaynaklar.DisplayMember = nameof(KaynakSatiri.Ozet);
        lstKaynaklar.SelectedIndexChanged += (_, _) => Onizle();
        VisibleChanged += async (_, _) => { if (Visible) await Yenile(); };
        btnYenile.Click += async (_, _) => await Yenile();
        cmbDers.EditValueChanged += async (_, _) =>
        {
            if (!Enabled || !Visible) return;
            await OkulApi.Calistir(this, lblDurum, () => KaynaklariYukle());
        };
        btnDosya.Click += (_, _) =>
        {
            using var sec = new OpenFileDialog { Filter = "PDF dosyası (*.pdf)|*.pdf", CheckFileExists = true };
            if (sec.ShowDialog(this) == DialogResult.OK) memIcerik.Text = sec.FileName;
        };
        btnAc.Click += (_, _) => Ac();
        btnKaydet.Click += Kaydet;
        btnSil.Click += Sil;
        btnVazgec.Click += (_, _) => Temizle();
        btnDuzenle.Click += (_, _) =>
        {
            if (Secili is not { } kaynak) return;
            duzenlenenId = kaynak.DersKaynagiId;
            txtBaslik.Text = kaynak.Baslik;
            secTur.SelectedItem = kaynak.KaynakTuru;
            memIcerik.Text = kaynak.Icerik;
            btnKaydet.Text = "Güncelle";
            btnVazgec.Visible = true;
            lstKaynaklar.Enabled = cmbDers.Enabled = false;
            Onizle();
        };
    }

    private void Temizle()
    {
        duzenlenenId = null;
        txtBaslik.Text = memIcerik.Text = "";
        btnKaydet.Text = "Kaydet";
        btnVazgec.Visible = false;
        lstKaynaklar.Enabled = cmbDers.Enabled = true;
        Onizle();
    }

    private Task Yenile() => OkulApi.Calistir(this, lblDurum, async () =>
    {
        var dersler = await OkulApi.Liste<DersListesiSatiri>("api/dersler");
        if (IsDisposed) return;
        var ders = dersler.FirstOrDefault(d => Equals(d.DersId, cmbDers.EditValue)) ?? dersler.FirstOrDefault();
        if (!Equals(cmbDers.EditValue, ders?.DersId) && duzenlenenId.HasValue) Temizle();
        cmbDers.Properties.DataSource = dersler;
        cmbDers.EditValue = ders?.DersId;
        await KaynaklariYukle();
    });

    private async Task KaynaklariYukle(string? mesaj = null)
    {
        lstKaynaklar.DataSource = null;
        btnKaydet.Enabled = false;
        Onizle();
        if (cmbDers.EditValue is not int dersId)
        {
            lblDurum.Text = "Önce Dersler ekranından bir ders ekle.";
            return;
        }
        var kaynaklar = await OkulApi.Liste<KaynakSatiri>($"{Adres}?dersId={dersId}");
        if (IsDisposed) return;
        lstKaynaklar.DataSource = kaynaklar;
        if (duzenlenenId.HasValue)
        {
            int index = kaynaklar.FindIndex(k => k.DersKaynagiId == duzenlenenId);
            if (index < 0) Temizle();
            else lstKaynaklar.SelectedIndex = index;
        }
        btnKaydet.Enabled = true;
        Onizle();
        lblDurum.Text = mesaj ?? $"{kaynaklar.Count} kaynak kayıtlı.";
    }

    private void Onizle()
    {
        var kaynak = Secili;
        memOnizleme.Text = kaynak?.Icerik ?? "";
        btnAc.Enabled = kaynak != null;
        btnAc.Text = kaynak?.KaynakTuru == "Not" ? "Oku" : "Aç";
        btnSil.Enabled = btnDuzenle.Enabled = kaynak != null && !duzenlenenId.HasValue;
    }

    private void Ac()
    {
        if (Secili is not { } kaynak) return;
        if (kaynak.KaynakTuru == "Not")
        {
            memOnizleme.Focus();
            memOnizleme.SelectionStart = 0;
            memOnizleme.ScrollToCaret();
            return;
        }

        // Yalnızca web adreslerini ve yerel PDF dosyalarını açarız.
        string hedef = kaynak.Icerik;
        if (WebAdresi(hedef) is { } web)
            hedef = web.AbsoluteUri;
        else if (kaynak.KaynakTuru != "PDF" || !YerelPdf(hedef) || !File.Exists(hedef))
        {
            lblDurum.Text = "Dosya veya bağlantı bulunamadı. Kaynağı düzenleyip adresi kontrol et.";
            return;
        }

        try { Process.Start(new ProcessStartInfo(hedef) { UseShellExecute = true }); }
        catch (Exception hata) when (hata is Win32Exception or InvalidOperationException or IOException)
        {
            lblDurum.Text = "Kaynak açılamadı. Dosya yolunu veya varsayılan uygulamayı kontrol et.";
        }
    }

    private static Uri? WebAdresi(string metin) =>
        Uri.TryCreate(metin, UriKind.Absolute, out var uri) && uri.Scheme is "https" or "http"
            && uri.Host.Length > 0 ? uri : null;

    private static bool YerelPdf(string yol) =>
        Path.IsPathFullyQualified(yol) && char.IsAsciiLetter(yol[0]) && yol[1] == ':' &&
        !yol[2..].Contains(':') && yol.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase);

    private async void Kaydet(object? sender, EventArgs e)
    {
        if (cmbDers.EditValue is not int dersId) return;
        string baslik = txtBaslik.Text.Trim();
        string icerik = memIcerik.Text.Trim();
        if (baslik.Length == 0 || icerik.Length == 0)
        {
            lblDurum.Text = "Başlık ve içerik gir.";
            if (baslik.Length == 0) txtBaslik.Focus(); else memIcerik.Focus();
            return;
        }
        if (secTur.Text != "Not" && WebAdresi(icerik) == null &&
            !(secTur.Text == "PDF" && YerelPdf(icerik)))
        {
            lblDurum.Text = secTur.Text == "PDF" ? "PDF dosyası seç veya geçerli bir bağlantı gir."
                : "http:// veya https:// ile başlayan geçerli bir bağlantı gir.";
            memIcerik.Focus();
            return;
        }
        await OkulApi.Calistir(this, lblDurum, async () =>
        {
            await OkulApi.Kaydet(Adres, duzenlenenId, new { dersId, baslik, kaynakTuru = secTur.Text, icerik });
            if (IsDisposed) return;
            Temizle();
            await KaynaklariYukle("Kaynak kaydedildi.");
        });
    }

    private async void Sil(object? sender, EventArgs e)
    {
        if (Secili is not { } kaynak || !OkulApi.Onayla(this, kaynak.Baslik)) return;
        await OkulApi.Calistir(this, lblDurum, async () =>
        {
            await OkulApi.Sil($"{Adres}/{kaynak.DersKaynagiId}");
            if (!IsDisposed) await KaynaklariYukle("Kaynak silindi.");
        });
    }
}

public record KaynakSatiri(int DersKaynagiId, int DersId, string Baslik, string KaynakTuru, string Icerik)
{
    public string Ozet => $"{KaynakTuru}   ·   {Baslik}";
}
