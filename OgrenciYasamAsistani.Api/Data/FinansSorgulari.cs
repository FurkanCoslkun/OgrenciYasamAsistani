using OgrenciYasamAsistani.Api.Models;

namespace OgrenciYasamAsistani.Api.Data;

public record HesapOzeti(int FinansHesabiId, string HesapAdi, string HesapTuru, decimal BaslangicBakiyesi,
    decimal Gelir, decimal Gider, decimal GelenTransfer, decimal GidenTransfer)
{
    // Bakiye bir sütuna yazılmaz. Düzenlenen ve silinen hareketler de böylece hesaba yansır.
    public decimal Bakiye => BaslangicBakiyesi + Gelir - Gider + GelenTransfer - GidenTransfer;
}

public record AylikHareket(decimal AylikGelir, decimal AylikGider, decimal GunlukGider);

internal static class FinansSorgulari
{
    // SQL her hesap için toplamları ayrı hesaplar. İşlemler ve transferler birbirini çoğaltmaz.
    public static IQueryable<HesapOzeti> Hesaplar(IQueryable<FinansHesabi> hesaplar,
        IQueryable<GelirGiderIslemi> islemler, IQueryable<HesapTransferi> transferler)
    {
        return hesaplar.OrderBy(h => h.HesapAdi).Select(h => new HesapOzeti(
            h.FinansHesabiId, h.HesapAdi, h.HesapTuru, h.BaslangicBakiyesi,
            islemler.Where(i => i.FinansHesabiId == h.FinansHesabiId && i.Kategori.IslemTuru == "Gelir").Sum(i => i.Tutar),
            islemler.Where(i => i.FinansHesabiId == h.FinansHesabiId && i.Kategori.IslemTuru == "Gider").Sum(i => i.Tutar),
            transferler.Where(t => t.HedefHesapId == h.FinansHesabiId).Sum(t => t.Tutar),
            transferler.Where(t => t.KaynakHesapId == h.FinansHesabiId).Sum(t => t.Tutar)));
    }

    public static IQueryable<AylikHareket> AyOzeti(IQueryable<GelirGiderIslemi> islemler, DateOnly bugun)
    {
        var ayBasi = new DateOnly(bugun.Year, bugun.Month, 1);
        return islemler.Where(i => i.Tarih >= ayBasi && i.Tarih <= bugun)
            .GroupBy(i => 1).Select(grup => new AylikHareket(
                grup.Sum(i => i.Kategori.IslemTuru == "Gelir" ? i.Tutar : 0m),
                grup.Sum(i => i.Kategori.IslemTuru == "Gider" ? i.Tutar : 0m),
                grup.Sum(i => i.Tarih == bugun && i.Kategori.IslemTuru == "Gider" ? i.Tutar : 0m)));
    }
}
