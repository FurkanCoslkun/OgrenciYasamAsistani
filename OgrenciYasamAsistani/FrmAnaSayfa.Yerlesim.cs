using DevExpress.XtraEditors.Controls;

namespace OgrenciYasamAsistani;

public partial class FrmAnaSayfa
{
    private readonly Label gorevSayisi = new(), harcama = new(), haftaOzeti = new();
    private readonly Label gelir = new(), gider = new(), gorevDetay = new();
    private readonly Label bakiyeDetay = new(), harcamaDetay = new();
    private readonly OranCubugu gelirCubugu = new(AnaTema.Yesil), giderCubugu = new(AnaTema.Turuncu);
    private readonly OranCubugu calismaCubugu = new(AnaTema.Mavi), gorevCubugu = new(AnaTema.Yesil);

    // Negatif değerler yüzde, pozitif değerler sabit yüksekliktir.
    private static TableLayoutPanel Bolum(params int[] satirlar)
    {
        var tablo = new TableLayoutPanel {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = satirlar.Length,
            BackColor = Color.White, Margin = new Padding(6), Padding = new Padding(15, 9, 15, 10)
        };
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (int boy in satirlar)
            tablo.RowStyles.Add(new RowStyle(boy < 0 ? SizeType.Percent : SizeType.Absolute, Math.Abs(boy)));
        return tablo;
    }

    private static TableLayoutPanel Satir(params int[] paylar)
    {
        var tablo = new TableLayoutPanel {
            Dock = DockStyle.Fill, ColumnCount = paylar.Length, RowCount = 1, Margin = Padding.Empty
        };
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        foreach (int pay in paylar)
            tablo.ColumnStyles.Add(new ColumnStyle(pay < 0 ? SizeType.Percent : SizeType.Absolute, Math.Abs(pay)));
        return tablo;
    }

    private static void Ekle(TableLayoutPanel tablo, params Control[] alanlar)
    {
        for (int i = 0; i < alanlar.Length; i++)
        {
            var alan = alanlar[i];
            alan.Dock = DockStyle.Fill;
            tablo.Controls.Add(alan, i % tablo.ColumnCount, i / tablo.ColumnCount);
        }
    }

    private static Label Etiket(string metin, Color renk, float boyut = 10, bool kalin = false) =>
        new() { Text = metin, Font = AnaTema.Yazi(boyut, kalin), ForeColor = renk,
            TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true, Margin = Padding.Empty };

    private static TableLayoutPanel Kart(string baslik, Label deger, Label detay, Color renk, OranCubugu? cubuk = null)
    {
        var kart = Bolum(23, 36, -100, 5);
        deger.Font = AnaTema.Yazi(14, true);
        deger.ForeColor = renk;
        deger.TextAlign = detay.TextAlign = ContentAlignment.MiddleLeft;
        deger.AutoEllipsis = detay.AutoEllipsis = true;
        deger.Margin = detay.Margin = Padding.Empty;
        detay.ForeColor = AnaTema.Soluk;
        Ekle(kart, Etiket(baslik, AnaTema.Soluk, 9, true), deger, detay);
        if (cubuk != null) kart.Controls.Add(cubuk, 0, 3);
        return kart;
    }

    private void YerlesimiHazirla()
    {
        SuspendLayout();
        SayfaTemasi.Dugme(btnYenile);
        BosAlan.Liste(lstBugunkuGorevler);
        SayfaTemasi.Dugme(btnGorevDurumu);
        SayfaTemasi.Dugme(btnSil);
        SayfaTemasi.Dugme(btnDuzenle);
        foreach (var liste in new[] { lstPlanlar, lstBugunkuGorevler })
        {
            liste.BorderStyle = BorderStyles.NoBorder;
            liste.Appearance.Font = AnaTema.Yazi(10);
            liste.Appearance.ForeColor = AnaTema.Metin;
            liste.ItemHeight = 29;
            liste.HorizontalScrollbar = true;
        }
        var ust = Satir(168, -100, 100);
        ust.Margin = new Padding(8, 6, 6, 6);
        Ekle(ust, lblHosGeldin, lblTarih, btnYenile);
        var kartlar = Satir(-23, -27, -25, -25);
        Ekle(kartlar, Kart("Görev ilerlemesi", gorevSayisi, gorevDetay, AnaTema.Yesil, gorevCubugu),
            Kart("Bugünkü çalışma", lblCalisma, haftaOzeti, AnaTema.Mavi, calismaCubugu),
            Kart("Toplam bakiye", lblFinans, bakiyeDetay, AnaTema.Metin),
            Kart("Bugünkü harcama", harcama, harcamaDetay, AnaTema.Turuncu));

        var ders = Bolum(30, -100, 31);
        lblDersOzeti.Font = AnaTema.Yazi(11, true);
        lblDersOzeti.ForeColor = AnaTema.Metin;
        lblDersOzeti.AutoEllipsis = lblSiradaki.AutoEllipsis = true;
        lblDersOzeti.TextAlign = lblSiradaki.TextAlign = ContentAlignment.MiddleLeft;
        lblSiradaki.BackColor = Color.FromArgb(232, 241, 255);
        lblSiradaki.ForeColor = AnaTema.Mavi;
        lblSiradaki.Padding = new Padding(8, 0, 0, 0);
        Ekle(ders, lblDersOzeti, grdBugun, lblSiradaki);

        var gorev = Bolum(30, -100, 39);
        var islemler = Satir(-100, 108, 94, 74);
        Ekle(islemler, lblGorevOzeti, btnGorevDurumu, btnDuzenle, btnSil);
        Ekle(gorev, lblGorevBaslik, lstBugunkuGorevler, islemler);

        var alt = Satir(-38, -62);
        var finans = Bolum(30, -50, 6, -50, 6);
        gelir.ForeColor = AnaTema.Yesil;
        gider.ForeColor = AnaTema.Turuncu;
        gelir.TextAlign = gider.TextAlign = ContentAlignment.MiddleLeft;
        gelir.AutoEllipsis = gider.AutoEllipsis = true;
        Ekle(finans, Etiket("Bu ay gelir ve gider", AnaTema.Metin, 11, true), gelir, gelirCubugu, gider, giderCubugu);
        var planlar = Bolum(30, -100);
        Ekle(planlar, Etiket("Bütçe ve birikim", AnaTema.Metin, 11, true), lstPlanlar);
        Ekle(alt, finans, planlar);

        // Küçük pencerelerde kontrolleri sıkıştırmak yerine sayfayı kaydırırız.
        var ana = Bolum(48, 132, -35, -34, -31);
        ana.Dock = DockStyle.None;
        ana.BackColor = AnaTema.Zemin;
        ana.Padding = new Padding(14, 6, 14, 10);
        Ekle(ana, ust, kartlar, ders, gorev, alt);
        Controls.Add(ana);
        void Sigdir()
        {
            int boy = Math.Max(ClientSize.Height, LogicalToDeviceUnits(710));
            ana.Size = new Size(ClientSize.Width, boy);
        }
        ClientSizeChanged += (_, _) => Sigdir();
        Sigdir();
        ResumeLayout(true);
    }

    private sealed class OranCubugu : Control
    {
        private readonly Color renk;
        private decimal oran;
        public OranCubugu(Color renk)
        {
            this.renk = renk;
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = AnaTema.Zemin;
            Dock = DockStyle.Fill;
            Margin = Padding.Empty;
        }
        public void Goster(decimal deger, decimal toplam)
        {
            oran = toplam <= 0 ? 0 : Math.Clamp(deger / toplam, 0, 1);
            Invalidate();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            using var firca = new SolidBrush(renk);
            e.Graphics.FillRectangle(firca, 0, 0, (int)(Width * oran), Height);
        }
    }
}
