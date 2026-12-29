using DevExpress.XtraCharts;
using DevExpress.XtraReports.UI;
using System.Globalization;
using static OgrenciYasamAsistani.FinansAlanlari;

namespace OgrenciYasamAsistani;

internal static class RaporIcerikleri
{
    public static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    public static OzetRaporu Calisma(List<HaftalikCalisma> dersler, string hafta)
    {
        // Bir derste hedefin üzerinde çalışmak diğer derslerin eksiğini kapatmaz.
        long kalan = dersler.Sum(d => Math.Max(0L, d.HedefDakika * 60L - d.HaftaSaniye));
        string ozet = CalismaOzeti.Hafta(dersler);
        if (dersler.Any(d => d.HedefId != null))
            ozet += Environment.NewLine + "Hedefler için kalan süre   " + CalismaOzeti.Sure(kalan);

        var rapor = new OzetRaporu("Haftalık Çalışma Raporu", hafta, ozet, "Kayıtlı ders bulunmuyor.",
            [("Ders", 32), ("Hedef", 17), ("Çalışılan", 19), ("Kalan", 18), ("İlerleme", 14)],
            dersler.Select(d => new[] {
                d.Ders, d.Hedef, d.Calisilan, d.Kalan, d.HedefId == null ? "—" : $"%{d.Yuzde}"
            }));

        if (dersler.Any(d => d.HaftaSaniye > 0))
        {
            var grafik = new XRChart { WidthF = rapor.PageWidth - 96, HeightF = 245, TopF = 24 };
            grafik.Titles.Add(new ChartTitle { Text = "Derslere göre çalışma süresi (dakika)" });
            var seri = new Series("Çalışılan dakika", ViewType.Bar) {
                ArgumentScaleType = ScaleType.Qualitative, ShowInLegend = false
            };
            // Aynı adlı dersler ayrı sütunlarda gösterilir.
            for (int i = 0; i < dersler.Count; i++)
            {
                var ders = dersler[i];
                seri.Points.Add(new SeriesPoint($"{i + 1}. {ders.DersAdi}", ders.HaftaSaniye / 60.0));
            }
            grafik.Series.Add(seri);
            var alt = new ReportFooterBand { HeightF = 270, KeepTogether = true };
            alt.Controls.Add(grafik);
            rapor.Bands.Add(alt);
        }
        return rapor;
    }

    public static OzetRaporu Devamsizlik(List<DevamsizlikOzeti> dersler, string tarih) =>
        new("Devamsızlık Raporu", tarih,
            $"Toplam {dersler.Sum(d => d.Kullanilan)} ders saati devamsızlık   •   Limiti dolan veya aşan {dersler.Count(d => d.Kalan <= 0)} ders",
            "Kayıtlı ders bulunmuyor.",
            [("Ders ve dönem", 36), ("Limit (sa)", 14), ("Kaçırılan (sa)", 16), ("Kalan (sa)", 14), ("Durum", 20)],
            dersler.Select(d => new[] {
                d.DersVeDonem, d.DevamsizlikLimiti?.ToString() ?? "—", d.Kullanilan.ToString(),
                d.KalanHak?.ToString() ?? "—", d.Durum
            }));

    public static OzetRaporu Butce(List<ButceSatiri> butceler, List<IslemSatiri> islemler, string ay)
    {
        // Genel bütçe ve kategori bütçeleri aynı gideri içerebilir. Toplamı işlemlerden alırız.
        decimal gelir = islemler.Where(i => i.IslemTuru == "Gelir").Sum(i => i.Tutar);
        decimal gider = islemler.Where(i => i.IslemTuru == "Gider").Sum(i => i.Tutar);
        return new("Aylık Bütçe Raporu", ay,
            $"Gelir   {TL(gelir)}     •     Gider   {TL(gider)}     •     Net   {TL(gelir - gider)}",
            "Bu ay için bütçe limiti belirlenmemiş.",
            [("Kapsam", 20), ("Limit", 19), ("Harcanan", 19), ("Kalan", 19), ("Kullanım / Durum", 23)],
            butceler.Select(b => new[] {
                b.Kapsam, TL(b.LimitTutar), TL(b.Harcanan), TL(b.Kalan),
                $"%{b.Yuzde.ToString("0.##", Turkce)}\n{b.Durum}"
            }));
    }

    public static OzetRaporu Birikim(List<BirikimSatiri> hedefler, string tarih) =>
        new("Birikim Hedefleri", tarih,
            $"Hedef sayısı   {hedefler.Count}     •     Tamamlanan   {hedefler.Count(h => h.Kalan == 0)}     •     Kalan tutar   {TL(hedefler.Sum(h => h.Kalan))}",
            "Henüz birikim hedefi eklenmemiş.",
            [("Hedef / Hesap", 23), ("Hedef tutar", 17), ("Biriken", 17), ("Kalan", 17), ("Tarih / İlerleme", 26)],
            hedefler.Select(h => new[] {
                $"{h.HedefAdi}\n{h.HesapAdi}", TL(h.HedefTutar), TL(h.Biriken), TL(h.Kalan),
                $"{h.HedefTarihi?.ToString("dd.MM.yyyy") ?? "Tarihsiz"}\n%{h.Yuzde.ToString("0.##", Turkce)} · {h.Durum}"
            }));
}
