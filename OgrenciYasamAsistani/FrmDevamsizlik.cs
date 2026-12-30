using DevExpress.XtraGrid.Views.Grid;

namespace OgrenciYasamAsistani;

public partial class FrmDevamsizlik : Form
{
    private readonly GridView tablo;
    private int? duzenlenenId;
    private bool tabloYukleniyor;
    private DevamsizlikOzeti? Ders => tablo.GetFocusedRow() as DevamsizlikOzeti;
    private DevamsizlikSatiri? Secili => lstGecmis.SelectedItem as DevamsizlikSatiri;

    public FrmDevamsizlik()
    {
        InitializeComponent();
        tablo = new GridView(grdOzet);
        grdOzet.MainView = tablo;
        TabloyuHazirla();
        lstGecmis.DisplayMember = nameof(DevamsizlikSatiri.Ozet);
        tablo.FocusedRowObjectChanged += async (_, _) =>
        {
            if (tabloYukleniyor || !Visible) return;
            Temizle();
            await OkulApi.Calistir(this, lblDurum, () => GecmisiYukle());
        };
        VisibleChanged += async (_, _) => { if (Visible) await Yenile(); };
        btnYenile.Click += async (_, _) => await Yenile();
        btnVazgec.Click += (_, _) => Temizle();
        btnKaydet.Click += Kaydet;
        btnSil.Click += Sil;
        btnDuzenle.Click += (_, _) =>
        {
            if (Secili is not { } satir) return;
            duzenlenenId = satir.DevamsizlikKaydiId;
            dtpTarih.Value = satir.Tarih.ToDateTime(TimeOnly.MinValue);
            txtSaat.Text = satir.DersSaati.ToString();
            btnKaydet.Text = "Güncelle";
            btnVazgec.Visible = true;
        };
    }

    private void TabloyuHazirla()
    {
        tablo.OptionsBehavior.Editable = false;
        tablo.OptionsBehavior.AutoPopulateColumns = false;
        tablo.OptionsView.ShowGroupPanel = false;
        tablo.OptionsView.ShowIndicator = false;
        tablo.OptionsView.RowAutoHeight = true;
        tablo.OptionsSelection.EnableAppearanceFocusedCell = false;
        tablo.OptionsCustomization.AllowFilter = false;
        tablo.RowHeight = 28;
        tablo.Columns.AddVisible(nameof(DevamsizlikOzeti.DersAdi), "Ders").Width = 190;
        tablo.Columns.AddVisible(nameof(DevamsizlikOzeti.DonemAdi), "Dönem").Width = 140;
        tablo.Columns.AddVisible(nameof(DevamsizlikOzeti.DevamsizlikLimiti), "Limit").Width = 70;
        tablo.Columns.AddVisible(nameof(DevamsizlikOzeti.Kullanilan), "Kullanılan").Width = 82;
        tablo.Columns.AddVisible(nameof(DevamsizlikOzeti.KalanHak), "Kalan").Width = 70;
        tablo.Columns.AddVisible(nameof(DevamsizlikOzeti.Durum), "Durum").Width = 145;
        tablo.RowCellStyle += (_, e) =>
        {
            if (e.Column.FieldName != nameof(DevamsizlikOzeti.Durum)
                || tablo.GetRow(e.RowHandle) is not DevamsizlikOzeti ders) return;
            e.Appearance.ForeColor = ders.DurumRengi();
            e.Appearance.BackColor = Color.White;
            e.Appearance.FontStyleDelta = FontStyle.Bold;
        };
    }

    private void Temizle()
    {
        duzenlenenId = null;
        dtpTarih.Value = DateTime.Today;
        txtSaat.Text = "";
        btnKaydet.Text = "Kayıt Ekle";
        btnVazgec.Visible = false;
    }

    private Task Yenile() => OkulApi.Calistir(this, lblDurum, () => OzetiYukle());

    private async Task OzetiYukle(string? mesaj = null)
    {
        var dersId = Ders?.DersId;
        var ozet = await OkulApi.Liste<DevamsizlikOzeti>("api/devamsizlik/ozet");
        if (IsDisposed) return;
        tabloYukleniyor = true;
        try
        {
            grdOzet.DataSource = ozet;
            // Sıralama değişse bile aynı dersin geçmişini açarız.
            int satir = dersId.HasValue ? tablo.LocateByValue(nameof(DevamsizlikOzeti.DersId), dersId.Value) : -1;
            tablo.FocusedRowHandle = satir >= 0 ? satir : 0;
        }
        finally { tabloYukleniyor = false; }
        if (dersId != Ders?.DersId) Temizle();
        await GecmisiYukle(mesaj);
    }

    private async Task GecmisiYukle(string? mesaj = null)
    {
        lstGecmis.DataSource = null;
        btnDuzenle.Enabled = btnSil.Enabled = btnKaydet.Enabled = false;
        if (Ders is not { } ders)
        {
            lblGecmis.Text = "Henüz ders yok.";
            lblDurum.Text = "Önce Dersler ekranından bir ders ekle.";
            return;
        }

        lblGecmis.Text = ders.DersVeDonem + "   —   Devamsızlık geçmişi";
        var kayitlar = await OkulApi.Liste<DevamsizlikSatiri>($"api/devamsizlik?dersId={ders.DersId}");
        if (IsDisposed || Ders?.DersId != ders.DersId) return;
        if (duzenlenenId.HasValue && !kayitlar.Any(k => k.DevamsizlikKaydiId == duzenlenenId)) Temizle();
        lstGecmis.DataSource = kayitlar;
        btnDuzenle.Enabled = btnSil.Enabled = kayitlar.Count > 0;
        btnKaydet.Enabled = true;
        lblDurum.Text = mesaj ?? $"{kayitlar.Count} kayıt  ·  Toplam {ders.Kullanilan} ders saati";
    }

    private async void Kaydet(object? sender, EventArgs e)
    {
        if (Ders is not { } ders) return;
        if (!int.TryParse(txtSaat.Text, out int dersSaati) || dersSaati < 1)
        {
            lblDurum.Text = "Kaçırdığın ders saatini pozitif bir tam sayı olarak yaz.";
            txtSaat.Focus();
            return;
        }
        var tarih = DateOnly.FromDateTime(dtpTarih.Value);
        if (tarih > DateOnly.FromDateTime(DateTime.Today))
        {
            lblDurum.Text = "Bugünü veya geçmiş bir tarihi seç.";
            dtpTarih.Focus();
            return;
        }
        await OkulApi.Calistir(this, lblDurum, async () =>
        {
            await OkulApi.Kaydet("api/devamsizlik", duzenlenenId, new { ders.DersId, tarih, dersSaati });
            if (IsDisposed) return;
            Temizle();
            await OzetiYukle("Devamsızlık kaydedildi.");
        });
    }

    private async void Sil(object? sender, EventArgs e)
    {
        if (Secili is not { } satir || !OkulApi.Onayla(this, satir.Ozet)) return;
        await OkulApi.Calistir(this, lblDurum, async () =>
        {
            await OkulApi.Sil($"api/devamsizlik/{satir.DevamsizlikKaydiId}");
            if (IsDisposed) return;
            if (duzenlenenId == satir.DevamsizlikKaydiId) Temizle();
            await OzetiYukle("Kayıt silindi.");
        });
    }
}

public record DevamsizlikSatiri(int DevamsizlikKaydiId, int DersId, DateOnly Tarih, int DersSaati)
{
    public string Ozet => $"{Tarih:dd.MM.yyyy}   —   {DersSaati} ders saati";
}

public class DevamsizlikOzeti : DersListesiSatiri
{
    public long Kullanilan { get; set; }
    public long? Kalan { get; set; }
    public long? KalanHak => Kalan.HasValue ? Math.Max(0, Kalan.Value) : null;

    // Limitin en az %80'i kullanıldığında uyarı gösteririz.
    private bool Kritik => DevamsizlikLimiti.HasValue && Kullanilan * 5 >= 4L * DevamsizlikLimiti.Value;
    public string Durum => Kalan switch
    {
        null => "Limit yok",
        < 0 => $"{-Kalan} saat aşıldı",
        0 => "Limit doldu",
        _ => Kritik ? "Kritik" : "Normal"
    };

    public Color DurumRengi() => Kalan switch
    {
        null => Color.DimGray,
        <= 0 => Color.Firebrick,
        _ => Kritik ? Color.FromArgb(168, 78, 0) : Color.FromArgb(24, 112, 70)
    };
}
