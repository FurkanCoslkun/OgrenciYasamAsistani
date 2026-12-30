using DevExpress.XtraEditors;
using System.Globalization;

namespace OgrenciYasamAsistani;

public partial class FrmDersProgrami : Form
{
    private const string Adres = "api/dersprogrami";
    private static readonly DayOfWeek[] Gunler = [DayOfWeek.Monday, DayOfWeek.Tuesday,
        DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday];
    private readonly List<string> gunAdlari = Gunler.Select(
        g => CultureInfo.GetCultureInfo("tr-TR").DateTimeFormat.GetDayName(g)).ToList();
    private List<DersListesiSatiri> dersler = [];
    private int? duzenlenenId;
    private ProgramSatiri? secili;
    private SimpleButton? seciliDugme;

    public FrmDersProgrami()
    {
        InitializeComponent();
        GunBasliklariniHazirla();
        pnlHafta.ClientSizeChanged += (_, _) => BasliklariHizala();
        secGun.Properties.Items.AddRange(gunAdlari.ToArray());
        secGun.SelectedIndex = Array.IndexOf(Gunler, DateTime.Today.DayOfWeek);
        dtpBaslangic.Value = DateTime.Today.AddHours(9);
        dtpBitis.Value = DateTime.Today.AddHours(10);
        VisibleChanged += async (_, _) => { if (Visible) await Yenile(); };
        btnYenile.Click += async (_, _) => await Yenile();
        cmbDonem.EditValueChanged += async (_, _) =>
        {
            if (!Enabled || !Visible) return;
            Temizle();
            await OkulApi.Calistir(this, lblDurum, () => DonemiYukle());
        };
        btnDuzenle.Click += (_, _) =>
        {
            if (secili is not { } satir) return;
            duzenlenenId = satir.DersProgramiId;
            cmbDers.EditValue = satir.DersId;
            secGun.SelectedIndex = Array.IndexOf(Gunler, satir.Gun);
            dtpBaslangic.Value = DateTime.Today.Add(satir.BaslangicSaati.ToTimeSpan());
            dtpBitis.Value = DateTime.Today.Add(satir.BitisSaati.ToTimeSpan());
            txtDerslik.Text = satir.Derslik ?? "";
            btnKaydet.Text = "Güncelle";
            btnVazgec.Visible = true;
            pnlHafta.Enabled = cmbDonem.Enabled = btnSil.Enabled = btnDuzenle.Enabled = false;
        };
        btnVazgec.Click += (_, _) => Temizle();
        btnKaydet.Click += Kaydet;
        btnSil.Click += Sil;
    }

    private void Temizle()
    {
        duzenlenenId = null;
        txtDerslik.Text = "";
        btnKaydet.Text = "Saati Ekle";
        btnVazgec.Visible = false;
        pnlHafta.Enabled = cmbDonem.Enabled = true;
        btnDuzenle.Enabled = btnSil.Enabled = secili != null;
    }

    private Task Yenile() => OkulApi.Calistir(this, lblDurum, async () =>
    {
        var donemler = await OkulApi.Liste<DonemSatiri>("api/donemler");
        dersler = await OkulApi.Liste<DersListesiSatiri>("api/dersler");
        if (IsDisposed) return;
        var secim = donemler.FirstOrDefault(d => Equals(d.DonemId, cmbDonem.EditValue))
            ?? donemler.FirstOrDefault(d => d.AktifMi) ?? donemler.FirstOrDefault();
        cmbDonem.Properties.DataSource = donemler;
        cmbDonem.EditValue = secim?.DonemId;
        await DonemiYukle();
    });

    private async Task DonemiYukle()
    {
        var liste = dersler.Where(d => Equals(d.DonemId, cmbDonem.EditValue) && d.DonemId.HasValue).ToList();
        var ders = liste.FirstOrDefault(d => Equals(d.DersId, cmbDers.EditValue)) ?? liste.FirstOrDefault();
        cmbDers.Properties.DataSource = liste;
        cmbDers.EditValue = ders?.DersId;
        await HaftayiYukle();
    }

    private async Task HaftayiYukle(string? mesaj = null)
    {
        btnKaydet.Enabled = false;
        if (cmbDonem.EditValue is not int donemId || cmbDers.EditValue is not int)
        {
            HaftayiCiz([]);
            Temizle();
            lblDurum.Text = "Önce Dönemler'den bir dönem ekle ve Dersler ekranında bu döneme ders ata.";
            return;
        }

        HaftayiCiz([], yukleniyor: true);
        var program = await OkulApi.Liste<ProgramSatiri>($"{Adres}?donemId={donemId}");
        if (IsDisposed) return;
        if (duzenlenenId.HasValue && !program.Any(p => p.DersProgramiId == duzenlenenId)) Temizle();
        HaftayiCiz(program);
        btnKaydet.Enabled = true;
        lblDurum.Text = mesaj ?? (program.Count == 0 ? "Bu dönem için henüz ders saati eklenmedi."
            : "Düzenlemek veya silmek için programdaki bir dersi seç.");
    }

    private void GunBasliklariniHazirla()
    {
        for (int i = 0; i < Gunler.Length; i++)
        {
            pnlGunler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 7));
            pnlGunler.Controls.Add(new Label
            {
                Text = gunAdlari[i], Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(1)
            }, i, 0);
        }
    }

    private void BasliklariHizala()
    {
        // Kaydırma çubuğu açılınca başlıklar ders sütunlarıyla hizalı kalır.
        pnlGunler.Width = pnlHafta.ClientSize.Width;
    }

    private void HaftayiCiz(List<ProgramSatiri> program, bool yukleniyor = false)
    {
        secili = null;
        seciliDugme = null;
        btnDuzenle.Enabled = btnSil.Enabled = false;
        while (pnlHafta.Controls.Count > 0) pnlHafta.Controls[0].Dispose();
        if (yukleniyor) return;

        for (int i = 0; i < Gunler.Length; i++)
        {
            bool bugun = Gunler[i] == DateTime.Today.DayOfWeek;
            var baslik = pnlGunler.Controls[i];
            baslik.BackColor = bugun ? AnaTema.Mavi : Color.FromArgb(232, 238, 245);
            baslik.ForeColor = bugun ? Color.White : AnaTema.Metin;
        }
        if (program.Count == 0)
        {
            string ipucu = cmbDers.EditValue is int
                ? "Dersi, günü ve saat aralığını seçip Saati Ekle’ye bas."
                : "Dönemler ekranından bir dönem oluştur ve Dersler ekranından o döneme ders ekle.";
            pnlHafta.Controls.Add(BosAlan.PanelOlustur("\uE8FD", "Haftalık ders programı boş", ipucu));
            BasliklariHizala();
            return;
        }

        // Her başlangıç saati tek satırdır. Aynı saatteki farklı günler yan yana görünür.
        var saatler = program.Select(p => p.BaslangicSaati).Distinct().Order().ToList();
        var tablo = new TableLayoutPanel
        {
            Name = "tblHafta", Dock = DockStyle.Top, ColumnCount = 7, RowCount = saatler.Count,
            Height = saatler.Count * 74, BackColor = Color.White, Margin = Padding.Empty
        };
        foreach (var saat in saatler) tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 74));
        for (int i = 0; i < Gunler.Length; i++)
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 7));
        foreach (var satir in program)
        {
            var dugme = new SimpleButton
            {
                Name = $"ders{satir.DersProgramiId}", Dock = DockStyle.Fill, Margin = new Padding(2),
                Text = $"{satir.Saat}\n{satir.DersAdi}\n{satir.Derslik}".TrimEnd(),
                ToolTip = $"{satir.DersAdi}   {satir.Saat}   {satir.Derslik}", AllowFocus = true
            };
            dugme.Appearance.BackColor = AnaTema.Zemin;
            dugme.Appearance.ForeColor = AnaTema.Metin;
            dugme.Appearance.Font = AnaTema.Yazi(9);
            dugme.Cursor = Cursors.Hand;
            dugme.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            dugme.Appearance.Options.UseTextOptions = true;
            dugme.Click += (_, _) =>
            {
                if (seciliDugme != null) seciliDugme.Appearance.BackColor = AnaTema.Zemin;
                secili = satir;
                seciliDugme = dugme;
                dugme.Appearance.BackColor = SayfaTemasi.Secim;
                btnDuzenle.Enabled = btnSil.Enabled = true;
                lblDurum.Text = $"{satir.DersAdi}  ·  {satir.Saat}  {satir.Derslik}";
            };
            tablo.Controls.Add(dugme, Array.IndexOf(Gunler, satir.Gun), saatler.IndexOf(satir.BaslangicSaati));
        }
        pnlHafta.Controls.Add(tablo);
        BasliklariHizala();
    }

    private async void Kaydet(object? sender, EventArgs e)
    {
        if (cmbDers.EditValue is not int dersId || secGun.SelectedIndex < 0) return;
        var gun = Gunler[secGun.SelectedIndex];
        var baslangicSaati = new TimeOnly(dtpBaslangic.Value.Hour, dtpBaslangic.Value.Minute);
        var bitisSaati = new TimeOnly(dtpBitis.Value.Hour, dtpBitis.Value.Minute);
        if (baslangicSaati >= bitisSaati)
        {
            lblDurum.Text = "Bitiş saati başlangıçtan sonra olmalı.";
            dtpBitis.Focus();
            return;
        }
        await OkulApi.Calistir(this, lblDurum, async () =>
        {
            await OkulApi.Kaydet(Adres, duzenlenenId, new { dersId, gun, baslangicSaati, bitisSaati, derslik = txtDerslik.Text });
            if (IsDisposed) return;
            Temizle();
            await HaftayiYukle("Ders saati kaydedildi.");
        });
    }

    private async void Sil(object? sender, EventArgs e)
    {
        if (secili is not { } satir || !OkulApi.Onayla(this, $"{satir.DersAdi} {satir.Saat}")) return;
        await OkulApi.Calistir(this, lblDurum, async () =>
        {
            await OkulApi.Sil($"{Adres}/{satir.DersProgramiId}");
            if (!IsDisposed) await HaftayiYukle("Ders saati silindi.");
        });
    }
}

public record ProgramSatiri(int DersProgramiId, int DersId, string DersAdi, DayOfWeek Gun,
    TimeOnly BaslangicSaati, TimeOnly BitisSaati, string? Derslik)
{
    public string Saat => $"{BaslangicSaati:HH:mm} – {BitisSaati:HH:mm}";
}
