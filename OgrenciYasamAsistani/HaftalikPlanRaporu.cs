using DevExpress.Drawing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using System.Globalization;

namespace OgrenciYasamAsistani;

internal sealed class HaftalikPlanRaporu : XtraReport
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");
    private static readonly Color Lacivert = Color.FromArgb(30, 54, 86);

    public HaftalikPlanRaporu(DateOnly pazartesi, List<HaftalikGorevSatiri> gorevler)
    {
        PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A4;
        Margins = new DXMargins(48, 48, 50, 45);
        float genislik = PageWidth - Margins.Left - Margins.Right;
        Font = new DXFont("Arial", 10);
        ForeColor = Lacivert;

        // Aynı görevin her tarihi ayrı bir satır ve ayrı bir tamamlanma hakkıdır.
        var satirlar = gorevler.OrderBy(g => g.Tarih).ThenBy(g => g.GorevTarihiId)
            .Select(g => new
            {
                Gun = g.Tarih.ToString("dd MMM dddd", Turkce),
                Ders = g.DersAdi ?? "Kişisel",
                Gorev = g.Baslik,
                Durum = g.TamamlandiMi ? "Tamamlandı" : "Bekliyor"
            }).ToList();
        DataSource = satirlar;
        int tamamlanan = gorevler.Count(g => g.TamamlandiMi);
        string ozet = gorevler.Count == 0 ? "Bu hafta için görev bulunmuyor."
            : $"Toplam {gorevler.Count}     /     Tamamlanan {tamamlanan}     /     Bekleyen {gorevler.Count - tamamlanan}     /     Tamamlanma %{100.0 * tamamlanan / gorevler.Count:0}";

        var baslik = new PageHeaderBand { HeightF = 140 };
        baslik.Controls.Add(new XRLabel {
            Text = "Haftalık Çalışma Planı", Font = new DXFont("Arial", 19, DXFontStyle.Bold),
            BoundsF = new RectangleF(0, 0, genislik, 36)
        });
        baslik.Controls.Add(new XRLabel {
            Text = pazartesi.ToString("d MMMM yyyy", Turkce) + " – " + pazartesi.AddDays(6).ToString("d MMMM yyyy", Turkce),
            BoundsF = new RectangleF(0, 38, genislik, 26)
        });
        baslik.Controls.Add(new XRLabel {
            Text = ozet, ForeColor = Color.Teal, Font = new DXFont("Arial", 11, DXFontStyle.Bold),
            BoundsF = new RectangleF(0, 72, genislik, 27)
        });
        baslik.Controls.Add(Satir(genislik, true));
        var detay = new DetailBand { HeightF = 34, KeepTogether = true };
        detay.Controls.Add(Satir(genislik, false));
        var alt = new PageFooterBand { HeightF = 30 };
        alt.Controls.Add(new XRPageInfo {
            WidthF = genislik, TextAlignment = TextAlignment.MiddleRight,
            TextFormatString = "Öğrenci Yaşam Asistanı     •     {0} / {1}"
        });
        Bands.AddRange(new Band[] { baslik, detay, alt });
    }

    private static XRTable Satir(float genislik, bool baslik)
    {
        var tablo = new XRTable {
            BoundsF = new RectangleF(0, baslik ? 106 : 0, genislik, 34),
            BackColor = baslik ? Lacivert : Color.White,
            ForeColor = baslik ? Color.White : Lacivert,
            TextAlignment = TextAlignment.MiddleLeft,
            Padding = new PaddingInfo(7, 7, 6, 6, 100),
            Borders = BorderSide.Bottom, BorderColor = Color.LightGray
        };
        tablo.BeginInit();
        var satir = new XRTableRow();
        tablo.Rows.Add(satir);
        // Başlık ve veri hücrelerinde aynı sütun genişliklerini kullanıyoruz.
        foreach (var (etiket, alan, pay) in new[] {
            ("Gün", "Gun", 22), ("Ders", "Ders", 23), ("Görev", "Gorev", 37), ("Durum", "Durum", 18) })
        {
            var hucre = new XRTableCell { Weight = pay, CanGrow = true, Multiline = true };
            if (baslik) hucre.Text = etiket;
            else hucre.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"[{alan}]"));
            satir.Cells.Add(hucre);
        }
        tablo.EndInit();
        return tablo;
    }
}
