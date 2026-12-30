using System.Drawing.Drawing2D;
using System.Globalization;

namespace OgrenciYasamAsistani;

// Takvim ve masa çizimi pencereyle birlikte ölçeklenir.
internal sealed class GirisPaneli : Panel
{
    private static readonly Color Mint = Color.FromArgb(84, 226, 201);
    private static readonly Color Mavi = Color.FromArgb(80, 133, 255);
    private static readonly Color Acik = Color.FromArgb(193, 215, 255);

    public GirisPaneli()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = AnaTema.Lacivert;
        AccessibleName = "Öğrenci Yaşam Asistanı";
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width == 0 || Height == 0) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        using var fon = new LinearGradientBrush(ClientRectangle, AnaTema.Lacivert, Color.FromArgb(25, 55, 105), 65f);
        g.FillRectangle(fon, ClientRectangle);
        float olcek = Math.Min(Width / 400f, Height / 600f);
        g.TranslateTransform((Width - 400 * olcek) / 2, (Height - 600 * olcek) / 2);
        g.ScaleTransform(olcek, olcek);
        using var halka = new Pen(Color.FromArgb(26, Acik), 1.5f);
        for (int i = 0; i < 4; i++)
            g.DrawEllipse(halka, 239 + i * 19, -218 + i * 19, 362 - i * 38, 362 - i * 38);

        // Açık kitap ve onay işareti.
        Kutu(g, Mint, 39, 54, 52, 52, 14);
        using var kalem = new Pen(AnaTema.Lacivert, 3) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };
        g.DrawLines(kalem, new Point[] { new(65, 74), new(51, 70), new(51, 89), new(65, 93), new(79, 89), new(79, 78) });
        g.DrawLine(kalem, 65, 74, 65, 93);
        g.DrawLines(kalem, new Point[] { new(70, 71), new(74, 75), new(81, 66) });
        Yazi(g, "Öğrenci Yaşam", 35, 135, 39, Color.White, true);
        Yazi(g, "Asistanı", 35, 180, 39, Color.White, true);
        Yazi(g, "Planla, çalış, hedeflerine ulaş.", 39, 251, 19, Acik);
        Kutu(g, Mint, 41, 297, 48, 4, 2);

        using var golge = new SolidBrush(Color.FromArgb(70, 5, 16, 40));
        g.FillEllipse(golge, 30, 519, 340, 25);
        Kutu(g, Acik, 28, 516, 344, 7, 3);
        Kutu(g, Color.FromArgb(90, 126, 193), 41, 523, 318, 5, 2);
        var konum = g.Save();
        g.TranslateTransform(26, 0);
        TakvimCiz(g, DateTime.Today);
        g.Restore(konum);

        // Masanın solundaki kitaplar.
        foreach (var (x, y, en, renk) in new[] {
            (47, 492, 100, Mavi), (35, 470, 102, Mint), (53, 448, 90, Color.FromArgb(255, 179, 97)) })
        {
            Kutu(g, renk, x, y, en, 22, 7);
            Kutu(g, Color.WhiteSmoke, x + 10, y + 5, en - 9, 12, 4);
            Kutu(g, Acik, x + 20, y + 10, en - 21, 2, 1);
        }
        using var dal = new Pen(Mint, 3);
        g.DrawLine(dal, 315, 478, 315, 413);
        using var yaprak = new SolidBrush(Mint);
        g.FillEllipse(yaprak, 307, 392, 16, 39);
        g.FillClosedCurve(yaprak, new Point[] { new(316, 459), new(329, 431), new(351, 423), new(342, 445) });
        yaprak.Color = Color.FromArgb(36, 175, 170);
        g.FillClosedCurve(yaprak, new Point[] { new(314, 449), new(292, 439), new(283, 417), new(302, 424) });
        Kutu(g, Mavi, 292, 468, 48, 48, 12);
        Kutu(g, Acik, 287, 466, 58, 10, 4);
        foreach (var (x, y) in new[] { (90, 385), (286, 346), (337, 372) })
        {
            g.DrawLine(dal, x - 5, y, x + 5, y);
            g.DrawLine(dal, x, y - 5, x, y + 5);
        }
    }

    private static void TakvimCiz(Graphics g, DateTime bugun)
    {
        Kutu(g, Color.White, 114, 360, 164, 156, 12);
        Kutu(g, Mavi, 114, 360, 164, 39, 10);
        using var bant = new SolidBrush(Mavi);
        g.FillRectangle(bant, 114, 387, 164, 12);
        for (int i = 0; i < 5; i++) Kutu(g, Acik, 136 + i * 28, 354, 7, 16, 3);
        Yazi(g, bugun.ToString("MMMM yyyy", CultureInfo.GetCultureInfo("tr-TR")), 196, 373, 15, Color.White, true, true);
        int ilk = ((int)new DateTime(bugun.Year, bugun.Month, 1).DayOfWeek + 6) % 7;
        for (int gun = 1; gun <= DateTime.DaysInMonth(bugun.Year, bugun.Month); gun++)
        {
            int sira = ilk + gun - 1;
            int x = 142 + sira % 7 * 18, y = 405 + sira / 7 * 18;
            if (gun == bugun.Day) Kutu(g, Mint, x - 9, y - 1, 18, 17, 6);
            Yazi(g, gun.ToString(), x, y, 11, AnaTema.Metin, gun == bugun.Day, true);
        }
    }

    private static void Kutu(Graphics g, Color renk, int x, int y, int en, int boy, int kose)
    {
        using var firca = new SolidBrush(renk);
        g.FillRoundedRectangle(firca, new Rectangle(x, y, en, boy), new Size(kose, kose));
    }

    private static void Yazi(Graphics g, string metin, int x, int y, int boyut, Color renk, bool kalin = false, bool ortala = false)
    {
        using var font = new Font("Segoe UI", boyut, kalin ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
        using var firca = new SolidBrush(renk);
        using var bicim = new StringFormat { Alignment = ortala ? StringAlignment.Center : StringAlignment.Near };
        g.DrawString(metin, font, firca, x, y, bicim);
    }
}
