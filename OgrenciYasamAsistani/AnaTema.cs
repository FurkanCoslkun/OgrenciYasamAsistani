using DevExpress.XtraEditors;
using System.Drawing.Drawing2D;

namespace OgrenciYasamAsistani;

internal static class AnaTema
{
    public static readonly Color Lacivert = Color.FromArgb(20, 34, 59);
    public static readonly Color Zemin = Color.FromArgb(242, 245, 250);
    public static readonly Color Metin = Color.FromArgb(26, 44, 73);
    public static readonly Color Soluk = Color.FromArgb(84, 104, 129);
    public static readonly Color Mavi = Color.FromArgb(40, 89, 202);
    public static readonly Color Yesil = Color.FromArgb(10, 123, 105);
    public static readonly Color Turuncu = Color.FromArgb(183, 79, 33);

    public static Font Yazi(float boyut, bool kalin = false) =>
        new("Segoe UI", boyut, kalin ? FontStyle.Bold : FontStyle.Regular);

    public static void Dugme(SimpleButton tus, Color renk)
    {
        tus.Cursor = Cursors.Hand;
        tus.Appearance.BackColor = renk;
        tus.Appearance.ForeColor = Color.White;
        tus.Appearance.Font = Yazi(9, true);
        tus.Appearance.Options.UseBackColor = tus.Appearance.Options.UseForeColor = true;
    }
}

// DevExpress tıklama ve klavye davranışını koruyarak seçili sayfayı renklendirir.
internal sealed class MenuDugmesi : SimpleButton
{
    [System.ComponentModel.DefaultValue("")]
    public string Simge { get; set; } = "";
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal bool SadeceSimge { get; set; }
    private bool uzerinde;

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); uzerinde = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); uzerinde = false; Invalidate(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(AnaTema.Lacivert);
        float oran = DeviceDpi / 96f;
        if (Height < 16 || Width < 45) return;
        if (!Enabled || uzerinde || Focused)
        {
            using var fon = new SolidBrush(!Enabled ? AnaTema.Mavi : Color.FromArgb(39, 58, 88));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.FillRoundedRectangle(fon, new Rectangle(0, 0, Width - 1, Height - 1), new Size(7, 7));
        }
        using var ikon = new Font("Segoe MDL2 Assets", 11);
        using var yazi = AnaTema.Yazi(9.5f, !Enabled);
        int pay = SadeceSimge ? Width : (int)(39 * oran);
        var bicim = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
        TextRenderer.DrawText(g, Simge, ikon, new Rectangle(0, 0, pay, Height),
            Enabled ? Color.FromArgb(159, 191, 237) : Color.White, bicim | TextFormatFlags.HorizontalCenter);
        if (SadeceSimge) return;
        TextRenderer.DrawText(g, Text, yazi, new Rectangle(pay, 0, Width - pay, Height),
            Enabled ? Color.FromArgb(224, 233, 247) : Color.White, bicim);
    }
}
