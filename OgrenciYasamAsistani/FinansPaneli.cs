using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace OgrenciYasamAsistani;

internal static class FinansPaneli
{
    // Genişlikleri oranla veririz. Pencere büyüdüğünde alanlar da genişler.
    public static TableLayoutPanel Satir(params (string Baslik, Control Kutu, int Pay)[] alanlar)
    {
        var satir = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = alanlar.Length, RowCount = 2, Margin = Padding.Empty };
        satir.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
        satir.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
        for (int i = 0; i < alanlar.Length; i++)
        {
            var (baslik, kutu, pay) = alanlar[i];
            satir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, pay));
            satir.Controls.Add(new Label { Text = baslik, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, i, 0);
            if (baslik.Length > 0) kutu.AccessibleName = baslik;
            kutu.Dock = DockStyle.Fill;
            satir.Controls.Add(kutu, i, 1);
        }
        return satir;
    }
}

// Finans formları aynı listeleme, düzenleme ve silme akışını kullanır.
internal sealed class FinansListesi<T> where T : class
{
    private readonly Form form;
    private readonly string adres;
    private readonly Func<T, int> kimlik;
    private readonly Func<T, string> silmeMetni;
    private readonly GridControl grid = new() { Dock = DockStyle.Fill };
    private readonly GridView tablo;
    private readonly Label durum = new() { Name = "lblDurum", Padding = new Padding(10, 0, 6, 0), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true };
    private readonly SimpleButton kaydet = new() { Text = "Ekle", Name = "btnKaydet" };
    private readonly SimpleButton vazgec = new() { Text = "Vazgeç", Name = "btnVazgec" };
    private readonly SimpleButton duzenle = new() { Text = "Düzenle", Name = "btnDuzenle" };
    private readonly SimpleButton sil = new() { Text = "Sil", Name = "btnSil" };
    private readonly SimpleButton yenile = new() { Text = "Yenile", Name = "btnYenile" };
    private readonly Label ozet = new()
    {
        Dock = DockStyle.Fill, Name = "lblOzet", BackColor = SayfaTemasi.Secim, ForeColor = AnaTema.Metin,
        Padding = new Padding(10, 0, 6, 0), TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true
    };
    private int? duzenlenenId;
    private T? Secili => tablo.GetFocusedRow() as T;
    public Func<Task> SecenekleriYukle { get; init; } = () => Task.CompletedTask;
    public Func<string> Filtre { get; init; } = () => "";
    public required Func<List<T>, string> Ozet { get; init; }
    public required Func<object> Veri { get; init; }
    public required Action<T> Duzenle { get; init; }
    public Func<T, bool> Degistirilebilir { get; init; } = _ => true;
    public required Action Temizle { get; init; }

    public FinansListesi(Form form, string adres, Func<T, int> kimlik, Func<T, string> silmeMetni)
    {
        this.form = form;
        this.adres = adres;
        this.kimlik = kimlik;
        this.silmeMetni = silmeMetni;
        tablo = new GridView(grid);
        grid.MainView = tablo;
        tablo.OptionsBehavior.Editable = false;
        tablo.OptionsBehavior.AutoPopulateColumns = false;
        tablo.OptionsView.ShowGroupPanel = false;
        tablo.OptionsView.ShowIndicator = false;
        tablo.OptionsSelection.EnableAppearanceFocusedCell = false;
        tablo.OptionsCustomization.AllowFilter = false;
        tablo.RowHeight = 30;
        tablo.FocusedRowChanged += (_, _) => Dugmeler();
        tablo.CustomColumnDisplayText += (_, e) =>
        {
            if (e.Value is decimal sayi)
                e.DisplayText = e.Column?.FieldName == "Yuzde" ? $"%{sayi:0.##}" : FinansAlanlari.TL(sayi);
            if (e.Value is DateOnly gun) e.DisplayText = gun.ToString("dd.MM.yyyy");
        };
    }

    public void Sutun(string alan, string baslik, int genislik) =>
        tablo.Columns.AddVisible(alan, baslik).Width = genislik;

    public void IlerlemeSutunu(string baslik, bool butce)
    {
        var sutun = tablo.Columns.AddVisible("Yuzde", baslik);
        sutun.Width = 140;
        tablo.RowHeight = 38;
        tablo.CustomDrawCell += (_, e) =>
        {
            if (e.Column != sutun || e.CellValue is not decimal yuzde) return;
            // Çubuk %100'de durur. Aşımın gerçek yüzdesi hücrede okunabilir.
            e.DefaultDraw();
            var renk = butce ? yuzde >= 100 ? Color.Firebrick : yuzde >= 80 ? Color.DarkOrange : Color.SeaGreen
                : yuzde >= 100 ? Color.SeaGreen : Color.SteelBlue;
            int genislik = Math.Max(0, e.Bounds.Width - 10);
            var iz = new Rectangle(e.Bounds.X + 5, e.Bounds.Bottom - 7, genislik, 4);
            e.Cache.FillRectangle(Color.FromArgb(214, 219, 224), iz);
            iz.Width = (int)(genislik * Math.Clamp(yuzde, 0m, 100m) / 100m);
            if (iz.Width > 0) e.Cache.FillRectangle(renk, iz);
            e.Handled = true;
        };
    }

    public void Kur(string baslik, Control[] giris, Control? filtre = null)
    {
        form.Text = baslik;
        form.AutoScaleMode = AutoScaleMode.Font;
        form.ClientSize = new Size(800, 500);
        form.AutoScroll = true;
        grid.AccessibleName = baslik;
        var panel = new TableLayoutPanel { ColumnCount = 1, Padding = new Padding(14, 10, 14, 6),
            Dock = DockStyle.Fill, MinimumSize = new Size(660, 420) };
        void SatirEkle(Control alan, int yukseklik)
        {
            int sira = panel.RowStyles.Count;
            panel.RowStyles.Add(yukseklik == 0 ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.Absolute, yukseklik));
            panel.Controls.Add(alan, 0, sira);
        }

        SatirEkle(ozet, 42);
        foreach (var satir in giris) SatirEkle(satir, 56);
        var islemler = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Margin = Padding.Empty };
        foreach (var dugme in new[] { kaydet, vazgec, duzenle, sil, yenile })
        {
            dugme.Size = new Size(102, 29);
            islemler.Controls.Add(dugme);
        }
        sil.Appearance.ForeColor = Color.Firebrick;
        sil.Appearance.Options.UseForeColor = true;
        SatirEkle(islemler, 39);
        if (filtre != null) SatirEkle(filtre, 56);
        SatirEkle(grid, 0);
        SatirEkle(durum, 36);
        form.Controls.Add(panel);

        form.VisibleChanged += async (_, _) => { if (form.Visible) await Yenile(); };
        yenile.Click += async (_, _) => await Yenile();
        kaydet.Click += async (_, _) => await Kaydet();
        sil.Click += async (_, _) => await Sil();
        vazgec.Click += (_, _) => { Temizle(); DuzenlemeyiBitir(); durum.Text = ""; };
        duzenle.Click += (_, _) =>
        {
            if (Secili is not { } satir || !Degistirilebilir(satir)) return;
            duzenlenenId = kimlik(satir);
            Duzenle(satir);
            Dugmeler();
            durum.Text = "Seçilen kaydı düzenliyorsun. Değişiklikleri kaydetmek için Güncelle'ye bas.";
        };
        Dugmeler();
    }

    private void Dugmeler()
    {
        kaydet.Text = duzenlenenId.HasValue ? "Güncelle" : "Ekle";
        vazgec.Enabled = duzenlenenId.HasValue;
        duzenle.Enabled = sil.Enabled = !duzenlenenId.HasValue && Secili is { } satir && Degistirilebilir(satir);
        grid.Enabled = !duzenlenenId.HasValue;
    }

    private void DuzenlemeyiBitir()
    {
        duzenlenenId = null;
        Dugmeler();
    }

    private Task Calistir(Func<Task> islem) => OkulApi.Calistir(form, durum, async () =>
    {
        try { await islem(); }
        catch (ArgumentException hata) { if (!form.IsDisposed) durum.Text = hata.Message; }
    });

    public Task Yenile() => Calistir(async () =>
    {
        await SecenekleriYukle();
        if (!form.IsDisposed) await Listele();
    });

    private async Task Listele(string? mesaj = null)
    {
        string sorgu = Filtre();
        grid.DataSource = null;
        ozet.Text = "";
        Dugmeler();
        var satirlar = await OkulApi.Liste<T>(adres + sorgu);
        if (form.IsDisposed) return;
        grid.DataSource = satirlar;
        ozet.Text = Ozet(satirlar);
        durum.Text = mesaj ?? (satirlar.Count == 0 ? "Bu listede henüz kayıt yok." : $"{satirlar.Count} kayıt");
        if (sorgu.Length > 0) durum.Text += "   ·   Filtre etkin";
        Dugmeler();
    }

    private Task Kaydet() => Calistir(async () =>
    {
        _ = Filtre(); // Tarih aralığı hatalıysa kayıt göndermeden önce uyar.
        var veri = Veri();
        bool guncelle = duzenlenenId.HasValue;
        await OkulApi.Kaydet(adres, duzenlenenId, veri);
        if (form.IsDisposed) return;
        Temizle();
        DuzenlemeyiBitir();
        await Listele(guncelle ? "Kayıt güncellendi." : "Kayıt eklendi.");
    });

    private async Task Sil()
    {
        if (Secili is not { } satir || !Degistirilebilir(satir) || !OkulApi.Onayla(form, silmeMetni(satir))) return;
        await Calistir(async () =>
        {
            _ = Filtre();
            await OkulApi.Sil($"{adres}/{kimlik(satir)}");
            if (!form.IsDisposed) await Listele("Kayıt silindi.");
        });
    }
}
