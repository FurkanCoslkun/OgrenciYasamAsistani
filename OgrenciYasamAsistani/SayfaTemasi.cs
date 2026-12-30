using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace OgrenciYasamAsistani;

internal static class SayfaTemasi
{
    public static readonly Color Secim = Color.FromArgb(219, 232, 255);
    private static readonly Color Silme = Color.FromArgb(175, 47, 60);
    private static readonly Color Ikincil = Color.FromArgb(228, 235, 246);

    public static void Uygula(Form form)
    {
        form.SuspendLayout();
        try
        {
            form.BackColor = AnaTema.Zemin;
            IcerigiBicimlendir(form);
        }
        finally { form.ResumeLayout(true); }
    }

    // Yalnızca kendi yerleşim panellerimizi dolaşırız. Takvim ve rapor
    // görüntüleyicinin iç kontrollerini DevExpress yönetmeye devam eder.
    private static void IcerigiBicimlendir(Control alan)
    {
        foreach (Control oge in alan.Controls)
        {
            switch (oge)
            {
                case PanelControl panel:
                    panel.Appearance.BackColor = AnaTema.Zemin;
                    panel.Appearance.Options.UseBackColor = true;
                    IcerigiBicimlendir(panel);
                    break;
                case Panel yerlesim:
                    IcerigiBicimlendir(yerlesim);
                    break;
                case CheckButton filtre:
                    filtre.Cursor = Cursors.Hand;
                    filtre.Appearance.Font = AnaTema.Yazi(9, true);
                    filtre.CustomDraw += (_, e) => DugmeCiz(filtre, e, filtre.Checked ? AnaTema.Mavi : Ikincil);
                    break;
                case SimpleButton tus:
                    Dugme(tus);
                    break;
                case ListBoxControl liste:
                    liste.Appearance.Font = AnaTema.Yazi(10);
                    liste.Appearance.ForeColor = AnaTema.Metin;
                    liste.Appearance.BackColor = Color.White;
                    liste.ItemHeight = Math.Max(30, liste.ItemHeight);
                    BosAlan.Liste(liste);
                    break;
                case GridControl { MainView: GridView tablo }:
                    Tablo(tablo);
                    BosAlan.Tablo(tablo);
                    break;
                case LabelControl etiket:
                    etiket.Appearance.ForeColor = AnaTema.Metin;
                    etiket.Appearance.Font = AnaTema.Yazi(9, etiket.Appearance.Font.Bold);
                    break;
                case Label yazi:
                    yazi.ForeColor = yazi.Name == "lblSure" ? AnaTema.Mavi :
                        yazi.Font.Bold ? AnaTema.Metin : AnaTema.Soluk;
                    if (yazi.Name is "lblDurum" or "lblOzet")
                    {
                        yazi.BackColor = Secim;
                        yazi.ForeColor = AnaTema.Metin;
                        yazi.AutoEllipsis = true;
                        yazi.Padding = new Padding(10, 0, 8, 0);
                    }
                    break;
                case TextEdit kutu:
                    kutu.Properties.Appearance.Font = AnaTema.Yazi(9);
                    kutu.Properties.Appearance.ForeColor = AnaTema.Metin;
                    kutu.Properties.AppearanceFocused.BackColor = Color.FromArgb(239, 246, 255);
                    break;
            }
        }
    }

    // DevExpress'in varsayılan kaplaması seçili filtre yazısını koyulaştırıyor.
    // Renkleri çizim anında seçerek klavye ve grup davranışını koruruz.
    private static void DugmeCiz(SimpleButton tus, ButtonCustomDrawEventArgs e, Color renk)
    {
        if (SystemInformation.HighContrast || e.Bounds.Width < 8 || e.Bounds.Height < 8) return;
        var g = e.Cache.Graphics;
        var alan = e.Bounds;
        var metin = renk == Ikincil ? AnaTema.Metin : Color.White;
        if (!tus.Enabled)
        {
            renk = Color.FromArgb(226, 231, 239);
            metin = Color.FromArgb(91, 106, 128);
        }
        else if (e.Info.State.HasFlag(DevExpress.Utils.Drawing.ObjectState.Pressed))
            renk = ControlPaint.Dark(renk, 0.06f);
        else if (e.Info.State.HasFlag(DevExpress.Utils.Drawing.ObjectState.Hot))
            renk = renk == Ikincil ? Secim : ControlPaint.Light(renk, 0.12f);

        var durum = g.Save();
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var arka = new SolidBrush(tus.Parent?.BackColor ?? AnaTema.Zemin);
        using var dolgu = new SolidBrush(renk);
        g.FillRectangle(arka, alan);
        g.FillRoundedRectangle(dolgu, alan, new Size(6, 6));
        g.Restore(durum);
        TextRenderer.DrawText(g, tus.Text, tus.Appearance.Font, alan, metin,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
            TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        if (tus.Focused)
            ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(alan, -3, -3), metin, renk);
        e.Handled = true;
    }

    public static void Dugme(SimpleButton tus)
    {
        Color renk = tus.Name switch
        {
            "btnSil" or "btnTekGun" or "btnTumGunler" => Silme,
            "btnBaslat" or "btnAktif" or "btnGorevDurumu" or "btnGonder" => AnaTema.Yesil,
            "btnDurdur" => AnaTema.Turuncu,
            "btnKaydet" or "btnDersEkle" or "btnGorevEkle" or "btnElle" or "btnAc"
                or "btnOlustur" or "btnPaylas" => AnaTema.Mavi,
            _ => Ikincil
        };
        AnaTema.Dugme(tus, renk);
        if (renk == Ikincil) tus.Appearance.ForeColor = AnaTema.Metin;
        tus.CustomDraw += (_, e) => DugmeCiz(tus, e, renk);
    }

    private static void Tablo(GridView tablo)
    {
        tablo.RowHeight = Math.Max(tablo.RowHeight, 34);
        tablo.ColumnPanelRowHeight = 34;
        tablo.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.False;
        tablo.OptionsView.EnableAppearanceEvenRow = true;
        tablo.Appearance.HeaderPanel.Font = AnaTema.Yazi(9, true);
        tablo.Appearance.HeaderPanel.ForeColor = AnaTema.Metin;
        tablo.Appearance.HeaderPanel.BackColor = Ikincil;
        tablo.Appearance.HeaderPanel.Options.UseBackColor = true;
        tablo.Appearance.Row.Font = AnaTema.Yazi(9);
        tablo.Appearance.Row.ForeColor = AnaTema.Metin;
        tablo.Appearance.EvenRow.BackColor = Color.FromArgb(248, 250, 254);
        tablo.Appearance.FocusedRow.BackColor = tablo.Appearance.HideSelectionRow.BackColor = Secim;
        tablo.Appearance.FocusedRow.ForeColor = tablo.Appearance.HideSelectionRow.ForeColor = AnaTema.Metin;
    }
}
