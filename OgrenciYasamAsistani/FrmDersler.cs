namespace OgrenciYasamAsistani;

public partial class FrmDersler : Form
{
    private List<DersListesiSatiri> dersler = new();
    private int? duzenlenenId;
    private DersListesiSatiri? Secili => lstDersler.SelectedItem as DersListesiSatiri;

    public FrmDersler()
    {
        InitializeComponent();
        lstDersler.DisplayMember = nameof(DersListesiSatiri.Ozet);
        cmbFiltre.EditValueChanged += (_, _) => Filtrele();
        VisibleChanged += async (_, _) => { if (Visible) await Yenile(); };
        btnYenile.Click += async (_, _) => await Yenile();
        btnDersEkle.Click += Kaydet;
        btnSil.Click += Sil;
        btnVazgec.Click += (_, _) => Temizle();
        btnDuzenle.Click += (_, _) =>
        {
            if (Secili is not { } ders) return;
            // Liste seçimi değişse bile düzenleme bu kimlik üzerinden yapılır.
            duzenlenenId = ders.DersId;
            txtDersAdi.Text = ders.DersAdi;
            txtLimit.Text = ders.DevamsizlikLimiti?.ToString() ?? "";
            cmbDonem.EditValue = ders.DonemId ?? 0;
            btnDersEkle.Text = "Güncelle";
            btnVazgec.Visible = true;
            txtDersAdi.Focus();
        };
    }

    private Task Yenile() => OkulApi.Calistir(this, lblDurum, async () =>
    {
        var donemler = await OkulApi.Liste<DonemSatiri>("api/donemler");
        if (IsDisposed) return;
        int secim = cmbDonem.EditValue is int id ? id : 0;
        int filtre = cmbFiltre.EditValue is int f ? f : -1;
        donemler.Insert(0, new DonemSatiri(0, "Dönem yok"));
        cmbDonem.Properties.DataSource = donemler;
        cmbDonem.EditValue = donemler.Any(d => d.DonemId == secim) ? secim : 0;
        cmbFiltre.Properties.DataSource = donemler.Prepend(new DonemSatiri(-1, "Tüm dönemler")).ToList();
        cmbFiltre.EditValue = donemler.Any(d => d.DonemId == filtre) ? filtre : -1;
        await DersleriYukle();
    });

    private async Task DersleriYukle(string? mesaj = null)
    {
        dersler = await OkulApi.Liste<DersListesiSatiri>("api/dersler");
        if (IsDisposed) return;
        Filtrele();
        if (mesaj != null) lblDurum.Text = mesaj;
    }

    private void Filtrele()
    {
        int filtre = cmbFiltre.EditValue is int id ? id : -1;
        var sonuc = dersler.Where(d => filtre == -1 || (d.DonemId ?? 0) == filtre).ToList();
        lstDersler.DataSource = sonuc;
        btnDuzenle.Enabled = btnSil.Enabled = sonuc.Count > 0;
        lblDurum.Text = $"{sonuc.Count} ders gösteriliyor.";
    }

    private void Temizle()
    {
        duzenlenenId = null;
        txtDersAdi.Text = txtLimit.Text = "";
        cmbDonem.EditValue = 0;
        btnDersEkle.Text = "Ders Ekle";
        btnVazgec.Visible = false;
    }

    private async void Kaydet(object? sender, EventArgs e)
    {
        string dersAdi = txtDersAdi.Text.Trim();
        if (dersAdi.Length == 0)
        {
            lblDurum.Text = "Ders adını yaz.";
            txtDersAdi.Focus();
            return;
        }
        int? devamsizlikLimiti = null;
        if (!string.IsNullOrWhiteSpace(txtLimit.Text))
        {
            if (!int.TryParse(txtLimit.Text, out int limit) || limit < 0)
            {
                lblDurum.Text = "Limit için sıfır veya pozitif bir tam sayı yaz.";
                txtLimit.Focus();
                return;
            }
            devamsizlikLimiti = limit;
        }

        int? donemId = cmbDonem.EditValue is int id && id > 0 ? id : null;
        await OkulApi.Calistir(this, lblDurum, async () =>
        {
            await OkulApi.Kaydet("api/dersler", duzenlenenId, new { dersAdi, donemId, devamsizlikLimiti });
            if (IsDisposed) return;
            Temizle();
            if (cmbFiltre.EditValue is int filtre && filtre != -1) cmbFiltre.EditValue = donemId ?? 0;
            await DersleriYukle("Ders kaydedildi.");
        });
    }

    private async void Sil(object? sender, EventArgs e)
    {
        if (Secili is not { } ders || !OkulApi.Onayla(this, ders.DersVeDonem)) return;
        await OkulApi.Calistir(this, lblDurum, async () =>
        {
            await OkulApi.Sil($"api/dersler/{ders.DersId}");
            if (IsDisposed) return;
            if (duzenlenenId == ders.DersId) Temizle();
            await DersleriYukle("Ders silindi.");
        });
    }
}
