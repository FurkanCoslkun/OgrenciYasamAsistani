using OgrenciYasamAsistani.Api.Models;

namespace OgrenciYasamAsistani.Api.Data;

public record ButceOzeti(int ButceId, int? GelirGiderKategoriId, string Kapsam, int Yil, int Ay,
    decimal LimitTutar, decimal Harcanan)
{
    // Aşım varsa kalan tutar negatif çıkar. Yüzdeyi 100'de kesmeyiz.
    public decimal Kalan => LimitTutar - Harcanan;
    public decimal Yuzde => decimal.Floor(Harcanan / LimitTutar * 10000m) / 100m;
}

public record BirikimOzeti(int BirikimHedefiId, string HedefAdi, decimal HedefTutar,
    int FinansHesabiId, string HesapAdi, decimal Biriken, DateOnly? HedefTarihi)
{
    public decimal Kalan => Math.Max(0m, HedefTutar - Biriken);
    public decimal Yuzde => decimal.Floor(Math.Clamp(Biriken / HedefTutar, 0m, 1m) * 10000m) / 100m;
}

internal static class PlanSorgulari
{
    public static IQueryable<ButceOzeti> Butceler(IQueryable<Butce> butceler,
        IQueryable<GelirGiderIslemi> islemler, int yil, int ay)
    {
        var ilkGun = new DateOnly(yil, ay, 1);
        var sonGun = new DateOnly(yil, ay, DateTime.DaysInMonth(yil, ay));
        var giderler = islemler.Where(i => i.Tarih >= ilkGun && i.Tarih <= sonGun && i.Kategori.IslemTuru == "Gider");

        // Genel bütçeyi kategorilerin toplamından değil doğrudan gider kayıtlarından hesaplarız.
        return butceler.Where(b => b.Yil == yil && b.Ay == ay)
            .OrderBy(b => b.GelirGiderKategoriId.HasValue)
            .ThenBy(b => b.Kategori == null ? "" : b.Kategori.KategoriAdi)
            .Select(b => new ButceOzeti(b.ButceId, b.GelirGiderKategoriId,
                b.Kategori == null ? "Genel bütçe" : b.Kategori.KategoriAdi, b.Yil, b.Ay, b.LimitTutar,
                giderler.Where(i => b.GelirGiderKategoriId == null || i.GelirGiderKategoriId == b.GelirGiderKategoriId)
                    .Sum(i => i.Tutar)));
    }

    // Hesaplarım ve ana sayfa ile aynı bakiye hesabını kullanırız.
    public static List<BirikimOzeti> Birikimler(IEnumerable<BirikimHedefi> hedefler, IEnumerable<HesapOzeti> hesaplar)
    {
        return hedefler.Join(hesaplar, h => h.FinansHesabiId, a => a.FinansHesabiId,
            (h, a) => new BirikimOzeti(h.BirikimHedefiId, h.HedefAdi, h.HedefTutar,
                a.FinansHesabiId, a.HesapAdi, a.Bakiye, h.HedefTarihi)).ToList();
    }
}
