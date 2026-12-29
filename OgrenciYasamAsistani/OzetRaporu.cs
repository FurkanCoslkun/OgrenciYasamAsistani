using DevExpress.Drawing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using System.Data;

namespace OgrenciYasamAsistani;

// Dört rapor aynı sayfa düzenini kullanır. Satır sayısı arttığında başlıklar tekrarlanır.
internal sealed class OzetRaporu : XtraReport
{
    private static readonly Color Lacivert = Color.FromArgb(30, 54, 86);
    private readonly DataTable veriler = new();
    public int SatirSayisi => veriler.Rows.Count;

    public OzetRaporu(string baslik, string donem, string ozet, string bosMesaj,
        (string Ad, int Pay)[] sutunlar, IEnumerable<string[]> satirlar)
    {
        PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A4;
        Margins = new DXMargins(48, 48, 50, 45);
        Font = new DXFont("Arial", 10);
        ForeColor = Lacivert;
        float en = PageWidth - Margins.Left - Margins.Right;
        for (int i = 0; i < sutunlar.Length; i++) veriler.Columns.Add($"Alan{i}");
        foreach (var satir in satirlar) veriler.Rows.Add(satir);
        DataSource = veriler;

        var ust = new PageHeaderBand { HeightF = 169 };
        ust.Controls.Add(new XRLabel {
            Text = baslik, Font = new DXFont("Arial", 19, DXFontStyle.Bold),
            BoundsF = new RectangleF(0, 0, en, 36)
        });
        ust.Controls.Add(new XRLabel { Text = donem, BoundsF = new RectangleF(0, 38, en, 26) });
        ust.Controls.Add(new XRLabel {
            Text = ozet, ForeColor = Color.Teal, Font = new DXFont("Arial", 10, DXFontStyle.Bold),
            BoundsF = new RectangleF(0, 70, en, 59), Multiline = true
        });
        var detay = new DetailBand { HeightF = 36, KeepTogether = true };
        if (SatirSayisi == 0)
            ust.Controls.Add(new XRLabel { Text = bosMesaj, BoundsF = new RectangleF(0, 133, en, 36) });
        else
        {
            ust.Controls.Add(Tablo(en, sutunlar, true));
            detay.Controls.Add(Tablo(en, sutunlar, false));
        }
        var alt = new PageFooterBand { HeightF = 30 };
        alt.Controls.Add(new XRPageInfo {
            WidthF = en, TextAlignment = TextAlignment.MiddleRight,
            TextFormatString = "Öğrenci Yaşam Asistanı     •     {0} / {1}"
        });
        Bands.AddRange(new Band[] { ust, detay, alt });
    }

    private static XRTable Tablo(float en, (string Ad, int Pay)[] sutunlar, bool baslik)
    {
        var tablo = new XRTable {
            BoundsF = new RectangleF(0, baslik ? 133 : 0, en, 36),
            BackColor = baslik ? Lacivert : Color.White,
            ForeColor = baslik ? Color.White : Lacivert,
            Padding = new PaddingInfo(6, 6, 6, 6, 100),
            Borders = BorderSide.Bottom, BorderColor = Color.LightGray
        };
        tablo.BeginInit();
        var satir = new XRTableRow();
        tablo.Rows.Add(satir);
        for (int i = 0; i < sutunlar.Length; i++)
        {
            var hucre = new XRTableCell {
                Weight = sutunlar[i].Pay, CanGrow = true, Multiline = true,
                TextAlignment = i == 0 ? TextAlignment.MiddleLeft : TextAlignment.MiddleCenter
            };
            if (baslik) hucre.Text = sutunlar[i].Ad;
            else hucre.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"[Alan{i}]"));
            satir.Cells.Add(hucre);
        }
        tablo.EndInit();
        return tablo;
    }
}
