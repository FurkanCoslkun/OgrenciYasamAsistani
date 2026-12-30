namespace OgrenciYasamAsistani;

public partial class FrmDonemler : Form
{
    private int? duzenlenenId;
    private DonemSatiri? Secili => lstDonemler.SelectedItem as DonemSatiri;

    public FrmDonemler()
    {
        InitializeComponent();
        lstDonemler.DisplayMember = nameof(DonemSatiri.Ozet);
        btnAktif.Click += async (_, _) =>
        {
            if (Secili is not { } donem) return;
            await OkulApi.Calistir(this, lblDurum, async () =>
            {
                await OkulApi.AktifYap(donem.DonemId);
                await Yukle("Ana Sayfa bu dönemin derslerini gösterecek.");
                if (!IsDisposed) lstDonemler.SelectedValue = donem.DonemId;
            });
        };
        lstDonemler.ValueMember = nameof(DonemSatiri.DonemId);
        VisibleChanged += async (_, _) => { if (Visible) await Yenile(); };
        btnYenile.Click += async (_, _) => await Yenile();
        btnVazgec.Click += (_, _) => Temizle();
        btnDuzenle.Click += (_, _) =>
        {
            if (Secili is not { } donem) return;
            duzenlenenId = donem.DonemId;
            txtDonemAdi.Text = donem.DonemAdi;
            btnKaydet.Text = "Güncelle";
            btnVazgec.Visible = true;
            txtDonemAdi.Focus();
        };
        btnKaydet.Click += async (_, _) =>
        {
            string ad = txtDonemAdi.Text.Trim();
            if (ad.Length == 0)
            {
                lblDurum.Text = "Dönem adını yaz.";
                txtDonemAdi.Focus();
                return;
            }
            await OkulApi.Calistir(this, lblDurum, async () =>
            {
                await OkulApi.Kaydet("api/donemler", duzenlenenId, new { donemAdi = ad });
                if (IsDisposed) return;
                Temizle();
                await Yukle("Dönem kaydedildi.");
            });
        };
        btnSil.Click += async (_, _) =>
        {
            if (Secili is not { } donem || !OkulApi.Onayla(this, donem.DonemAdi)) return;
            await OkulApi.Calistir(this, lblDurum, async () =>
            {
                await OkulApi.Sil($"api/donemler/{donem.DonemId}");
                if (IsDisposed) return;
                if (duzenlenenId == donem.DonemId) Temizle();
                await Yukle("Dönem silindi.");
            });
        };
    }

    private void Temizle()
    {
        duzenlenenId = null;
        txtDonemAdi.Text = "";
        btnKaydet.Text = "Dönem Ekle";
        btnVazgec.Visible = false;
    }

    private Task Yenile() => OkulApi.Calistir(this, lblDurum, () => Yukle());

    private async Task Yukle(string? mesaj = null)
    {
        var donemler = await OkulApi.Liste<DonemSatiri>("api/donemler");
        if (IsDisposed) return;
        lstDonemler.DataSource = donemler;
        btnAktif.Enabled = btnDuzenle.Enabled = btnSil.Enabled = donemler.Count > 0;
        lblDurum.Text = mesaj ?? (donemler.Any(d => d.AktifMi) ? $"{donemler.Count} dönem kayıtlı."
            : "Ana Sayfa için bir dönem seçip Aktif Yap'a bas.");
    }
}
