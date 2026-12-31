using OgrenciYasamAsistani.Api.Data;
using OgrenciYasamAsistani.Api.Models;

internal static class HesapTestleri
{
    public static void Calistir()
    {
        var gun = new DateOnly(2028, 2, 29);
        var gelir = new GelirGiderKategori { KategoriAdi = "Burs", IslemTuru = "Gelir" };
        var gider = new GelirGiderKategori { KategoriAdi = "Yol", IslemTuru = "Gider" };
        var hesaplar = new FinansHesabi[] {
            new() { FinansHesabiId=1, HesapAdi="A", HesapTuru="Banka", BaslangicBakiyesi=100 },
            new() { FinansHesabiId=2, HesapAdi="B", HesapTuru="Nakit" }
        }.AsQueryable();
        var hareketler = new List<GelirGiderIslemi> {
            new() { FinansHesabiId=1, Kategori=gelir, GelirGiderKategoriId=1, Tarih=gun, Tutar=20 },
            new() { FinansHesabiId=1, Kategori=gider, GelirGiderKategoriId=2, Tarih=gun, Tutar=10.25m },
            new() { FinansHesabiId=1, Kategori=gider, GelirGiderKategoriId=2, Tarih=gun.AddDays(-28), Tutar=5 },
            new() { FinansHesabiId=1, Kategori=gider, GelirGiderKategoriId=2, Tarih=gun.AddDays(-29), Tutar=2 }
        };
        var transfer = new HesapTransferi { KaynakHesapId=1, HedefHesapId=2, Tutar=25 };
        var islemler = hareketler.AsQueryable();
        var bakiyeler = FinansSorgulari.Hesaplar(hesaplar, islemler, new[] { transfer }.AsQueryable());
        if (bakiyeler.First().Bakiye != 77.75m || bakiyeler.Last().Bakiye != 25 ||
            bakiyeler.Sum(h => h.Bakiye) != 102.75m) throw new Exception("Transfer veya bakiye hatalı");
        if (FinansSorgulari.AyOzeti(islemler, gun).Single() != new AylikHareket(20,15.25m,10.25m))
            throw new Exception("Şubat ayı özeti hatalı");
        var limitler = new Butce[] {
            new() { Yil=2028, Ay=2, LimitTutar=10 },
            new() { Yil=2028, Ay=2, LimitTutar=20, GelirGiderKategoriId=2, Kategori=gider }
        }.AsQueryable();
        var plan = PlanSorgulari.Butceler(limitler, islemler, 2028, 2);
        if (plan.First().Kalan != -5.25m || plan.First().Yuzde != 152.5m || plan.Last().Harcanan != 15.25m)
            throw new Exception("Bütçe aşımı veya kapsam hatalı");
        var hedef = new BirikimHedefi { FinansHesabiId=2, HedefAdi="Kitap", HedefTutar=20 };
        if (PlanSorgulari.Birikimler([hedef], bakiyeler).Single() is not { Kalan:0, Yuzde:100 })
            throw new Exception("Birikim hedefi hatalı");
        transfer.Tutar = 10;
        hareketler.RemoveAt(1);
        if (bakiyeler.First().Bakiye != 103 || plan.First().Kalan != 5 ||
            PlanSorgulari.Birikimler([hedef], bakiyeler).Single().Yuzde != 50)
            throw new Exception("İşlem silme veya transfer düzenleme hesaba yansımadı");
        Console.WriteLine("Geçti: bakiye, transfer, ay sınırı, bütçe, birikim ve yeniden hesaplama.");
    }
}
