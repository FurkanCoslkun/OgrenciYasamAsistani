using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using OgrenciYasamAsistani.Api.Data;
using OgrenciYasamAsistani.Api.Models;

namespace OgrenciYasamAsistani.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/finans")]
public partial class FinansController(AppDbContext db) : ControllerBase
{
    private Task<List<HesapOzeti>> HesaplariOku() =>
        FinansSorgulari.Hesaplar(db.FinansHesaplari, db.GelirGiderIslemleri, db.HesapTransferleri).ToListAsync();

    [HttpGet("ozet")]
    public async Task<IActionResult> Ozet()
    {
        var bugun = DateOnly.FromDateTime(DateTime.Today);
        var hesaplar = await HesaplariOku();
        var ay = await FinansSorgulari.AyOzeti(db.GelirGiderIslemleri, bugun)
            .SingleOrDefaultAsync() ?? new AylikHareket(0, 0, 0);
        var butceler = await ButceleriOku(bugun.Year, bugun.Month);
        var birikimler = await BirikimleriOku(hesaplar);
        return Ok(new { ToplamBakiye = hesaplar.Sum(h => h.Bakiye), ay.GunlukGider, ay.AylikGelir,
            ay.AylikGider, Butceler = butceler, Birikimler = birikimler });
    }

    [HttpGet("hesaplar")]
    public async Task<IActionResult> Hesaplar() => Ok(await HesaplariOku());

    [HttpPost("hesaplar")]
    public Task<IActionResult> HesapEkle(HesapIstegi istek) => HesapKaydet(null, istek);

    [HttpPut("hesaplar/{id:int}")]
    public Task<IActionResult> HesapDuzenle(int id, HesapIstegi istek) => HesapKaydet(id, istek);

    private async Task<IActionResult> HesapKaydet(int? id, HesapIstegi istek)
    {
        string ad = istek.HesapAdi.Trim();
        if (ad.Length is 0 or > 80 || istek.HesapTuru is not ("Nakit" or "Banka"))
            return BadRequest("Hesap adını gir ve Nakit veya Banka seç.");
        if (!ParaGecerli(istek.BaslangicBakiyesi))
            return BadRequest("Başlangıç bakiyesi en fazla iki ondalık basamak içerebilir.");
        var hesap = id.HasValue ? await db.FinansHesaplari.FindAsync(id.Value)
            : new FinansHesabi { KullaniciId = db.KullaniciId, HesapAdi = ad, HesapTuru = istek.HesapTuru };
        if (hesap == null) return NotFound();
        hesap.HesapAdi = ad;
        hesap.HesapTuru = istek.HesapTuru;
        hesap.BaslangicBakiyesi = istek.BaslangicBakiyesi;
        if (!id.HasValue) db.FinansHesaplari.Add(hesap);
        return await DegisiklikleriKaydet(id.HasValue ? null : () => hesap.FinansHesabiId);
    }

    [HttpDelete("hesaplar/{id:int}")]
    public async Task<IActionResult> HesapSil(int id)
    {
        var hesap = await db.FinansHesaplari.FindAsync(id);
        if (hesap == null) return NotFound();
        if (await db.GelirGiderIslemleri.AnyAsync(i => i.FinansHesabiId == id) ||
            await db.HesapTransferleri.AnyAsync(t => t.KaynakHesapId == id || t.HedefHesapId == id))
            return Conflict("İşlem veya transfer geçmişi olan hesap silinemez.");
        if (await db.BirikimHedefleri.AnyAsync(h => h.FinansHesabiId == id))
            return Conflict("Bu hesap bir birikim hedefine bağlı. Önce hedefi düzenle veya kaldır.");
        db.FinansHesaplari.Remove(hesap);
        return await DegisiklikleriKaydet();
    }

    [HttpGet("kategoriler")]
    public async Task<IActionResult> Kategoriler() => Ok(await db.GelirGiderKategorileri.AsNoTracking()
        .OrderBy(k => k.IslemTuru).ThenBy(k => k.KategoriAdi)
        .Select(k => new { k.GelirGiderKategoriId, k.KategoriAdi, k.IslemTuru, Hazir = k.KullaniciId == null })
        .ToListAsync());

    [HttpPost("kategoriler")]
    public Task<IActionResult> KategoriEkle(KategoriIstegi istek) => KategoriKaydet(null, istek);

    [HttpPut("kategoriler/{id:int}")]
    public Task<IActionResult> KategoriDuzenle(int id, KategoriIstegi istek) => KategoriKaydet(id, istek);

    private async Task<IActionResult> KategoriKaydet(int? id, KategoriIstegi istek)
    {
        string ad = istek.KategoriAdi.Trim();
        if (ad.Length is 0 or > 60 || istek.IslemTuru is not ("Gelir" or "Gider"))
            return BadRequest("Kategori adını gir ve Gelir veya Gider seç.");
        var kategori = id.HasValue ? await db.GelirGiderKategorileri.FindAsync(id.Value)
            : new GelirGiderKategori { KullaniciId = db.KullaniciId, KategoriAdi = ad, IslemTuru = istek.IslemTuru };
        if (kategori == null) return NotFound();
        if (kategori.KullaniciId == null) return Conflict("Hazır kategoriler değiştirilemez.");
        if (await db.GelirGiderKategorileri.AnyAsync(k =>
            k.IslemTuru == istek.IslemTuru && k.KategoriAdi == ad && k.GelirGiderKategoriId != id))
            return Conflict("Bu türde aynı isimli bir kategori zaten var.");
        // Eski giderlerin sonradan gelire dönüşmesini önle.
        if (id.HasValue && kategori.IslemTuru != istek.IslemTuru &&
            await db.GelirGiderIslemleri.AnyAsync(i => i.GelirGiderKategoriId == id))
            return Conflict("İşlem yapılan kategorinin türü değiştirilemez.");
        if (id.HasValue && kategori.IslemTuru != istek.IslemTuru &&
            await db.Butceler.AnyAsync(b => b.GelirGiderKategoriId == id))
            return Conflict("Bütçesi olan kategori gelir türüne dönüştürülemez.");
        kategori.KategoriAdi = ad;
        kategori.IslemTuru = istek.IslemTuru;
        if (!id.HasValue) db.GelirGiderKategorileri.Add(kategori);
        return await DegisiklikleriKaydet(id.HasValue ? null : () => kategori.GelirGiderKategoriId);
    }

    [HttpDelete("kategoriler/{id:int}")]
    public async Task<IActionResult> KategoriSil(int id)
    {
        var kategori = await db.GelirGiderKategorileri.FindAsync(id);
        if (kategori == null) return NotFound();
        if (kategori.KullaniciId == null) return Conflict("Hazır kategoriler silinemez.");
        if (await db.GelirGiderIslemleri.AnyAsync(i => i.GelirGiderKategoriId == id))
            return Conflict("İşlem geçmişi olan kategori silinemez.");
        if (await db.Butceler.AnyAsync(b => b.GelirGiderKategoriId == id))
            return Conflict("Bu kategoriye bağlı bir bütçe var. Önce bütçeyi düzenle veya kaldır.");
        db.GelirGiderKategorileri.Remove(kategori);
        return await DegisiklikleriKaydet();
    }

    private static bool ParaGecerli(decimal tutar) =>
        Math.Abs(tutar) <= 9999999999999999.99m && decimal.Round(tutar, 2) == tutar;

    // SQL Server yeni kaydın kimliğini SaveChangesAsync tamamlandığında verir.
    private async Task<IActionResult> DegisiklikleriKaydet(Func<int>? yeniId = null,
        string cakismaMesaji = "Bu isimde bir hesap veya aynı türde bir kategori zaten var.")
    {
        try
        {
            await db.SaveChangesAsync();
            return yeniId == null ? NoContent() : StatusCode(201, new { Id = yeniId() });
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict("Kayıt değişmiş. Listeyi yenile.");
        }
        catch (DbUpdateException hata) when (hata.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Conflict(cakismaMesaji);
        }
        catch (DbUpdateException hata) when (hata.InnerException is SqlException { Number: 547 })
        {
            return Conflict("Bağlı kayıtları kontrol edip listeyi yenile.");
        }
    }
}
