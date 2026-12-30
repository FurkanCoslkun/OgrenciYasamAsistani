using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Grid;

namespace OgrenciYasamAsistani;

public partial class FrmCalismaHedefleri : Form
{
    private const string Adres = "api/calismalar/hedefler";
    private readonly GridView tablo;
    private HaftalikCalisma? Secili => tablo.GetFocusedRow() as HaftalikCalisma;

    public FrmCalismaHedefleri()
    {
        InitializeComponent();
        tablo = new GridView(grdHedefler);
        grdHedefler.MainView = tablo;
        tablo.OptionsBehavior.Editable = false;
        tablo.OptionsBehavior.AutoPopulateColumns = false;
        tablo.OptionsView.ShowGroupPanel = false;
        tablo.OptionsView.ShowIndicator = false;
        tablo.OptionsSelection.EnableAppearanceFocusedCell = false;
        tablo.OptionsCustomization.AllowFilter = false;
        tablo.RowHeight = 32;
        tablo.Columns.AddVisible(nameof(HaftalikCalisma.Ders), "Ders / Dönem").Width = 245;
        tablo.Columns.AddVisible(nameof(HaftalikCalisma.Hedef), "Hedef").Width = 106;
        tablo.Columns.AddVisible(nameof(HaftalikCalisma.Calisilan), "Çalışılan").Width = 135;
        tablo.Columns.AddVisible(nameof(HaftalikCalisma.Kalan), "Kalan").Width = 135;
        var cubuk = new RepositoryItemProgressBar { ShowTitle = true };
        grdHedefler.RepositoryItems.Add(cubuk);
        var yuzde = tablo.Columns.AddVisible(nameof(HaftalikCalisma.Yuzde), "İlerleme");
        yuzde.Width = 135;
        yuzde.ColumnEdit = cubuk;
        tablo.FocusedRowChanged += (_, _) => SecimiGoster();
        btnOnceki.Click += (_, _) => dtHafta.Value = dtHafta.Value.AddDays(-7);
        btnSonraki.Click += (_, _) => dtHafta.Value = dtHafta.Value.AddDays(7);
        btnBugun.Click += async (_, _) =>
        {
            if (dtHafta.Value.Date == DateTime.Today) await Yenile();
            else dtHafta.Value = DateTime.Today;
        };
        dtHafta.ValueChanged += async (_, _) => { if (Visible) await Yenile(); };
        btnYenile.Click += async (_, _) => await Yenile();
        VisibleChanged += async (_, _) => { if (Visible) await Yenile(); };
        btnKaydet.Click += async (_, _) =>
        {
            if (Secili is not { } ders) return;
            int hedefDakika = (int)(numSaat.Value * 60 + numDakika.Value);
            if (hedefDakika is < 1 or > 10080)
            {
                lblDurum.Text = "Hedef 1 dakika ile 168 saat arasında olmalı.";
                numSaat.Focus();
                return;
            }
            var tarih = DateOnly.FromDateTime(dtHafta.Value);
            await OkulApi.Calistir(this, lblDurum, async () =>
            {
                await OkulApi.Kaydet(Adres, ders.HedefId, new { ders.DersId, tarih, hedefDakika });
                if (!IsDisposed) await Yukle("Haftalık hedef kaydedildi.");
            });
        };
        btnSil.Click += async (_, _) =>
        {
            if (Secili is not { HedefId: int id } ders || !OkulApi.Onayla(this, $"{ders.Ders} haftalık hedefi")) return;
            await OkulApi.Calistir(this, lblDurum, async () =>
            {
                await OkulApi.Sil($"{Adres}/{id}");
                if (!IsDisposed) await Yukle("Hedef silindi. Çalışma kayıtların korundu.");
            });
        };
        SecimiGoster();
    }

    private void SecimiGoster()
    {
        var ders = Secili;
        lblSecim.Text = ders?.Ders ?? "Ders seç";
        numSaat.Value = (ders?.HedefDakika ?? 0) / 60;
        numDakika.Value = (ders?.HedefDakika ?? 0) % 60;
        btnKaydet.Enabled = numSaat.Enabled = numDakika.Enabled = ders != null;
        btnSil.Enabled = ders?.HedefId != null;
        btnKaydet.Text = ders?.HedefId == null ? "Hedef ekle" : "Hedefi güncelle";
    }

    private Task Yenile() => OkulApi.Calistir(this, lblDurum, () => Yukle());

    private async Task Yukle(string? mesaj = null)
    {
        var tarih = dtHafta.Value.Date;
        var pazartesi = tarih.AddDays(-(((int)tarih.DayOfWeek + 6) % 7));
        btnOnceki.Enabled = tarih.AddDays(-7) >= dtHafta.MinDate;
        btnSonraki.Enabled = tarih.AddDays(7) <= dtHafta.MaxDate;
        lblHafta.Text = $"{pazartesi:dd MMMM yyyy}  –  {pazartesi.AddDays(6):dd MMMM yyyy}";
        lblOzet.Text = "";
        int? dersId = Secili?.DersId;
        grdHedefler.DataSource = null;
        SecimiGoster();
        var dersler = await OkulApi.Liste<HaftalikCalisma>(CalismaOzeti.Adres(tarih));
        if (IsDisposed) return;
        grdHedefler.DataSource = dersler;
        if (dersId.HasValue)
        {
            int satir = tablo.LocateByValue(nameof(HaftalikCalisma.DersId), dersId.Value);
            if (satir >= 0) tablo.FocusedRowHandle = satir;
        }
        SecimiGoster();
        lblOzet.Text = CalismaOzeti.Hafta(dersler);
        lblDurum.Text = mesaj ?? (dersler.Count == 0 ? "Önce Dersler ekranından bir ders ekle."
            : "Tablodan bir ders seçip bu hafta için hedefini gir.");
    }
}
