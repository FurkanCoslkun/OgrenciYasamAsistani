using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciYasamAsistani.Api.Data;
using OgrenciYasamAsistani.Api.Models;

namespace OgrenciYasamAsistani.Api.Controllers;

public partial class FinansController
{
    private Task<List<ButceOzeti>> ButceleriOku(int yil, int ay) =>
        PlanSorgulari.Butceler(db.Butceler, db.GelirGiderIslemleri, yil, ay).ToListAsync();

    [HttpGet("butceler")]
    public async Task<IActionResult> Butceler(int yil, int ay)
    {
        if (yil is < 1 or > 9999 || ay is < 1 or > 12) return BadRequest("Geçerli bir yıl ve ay seç.");
        return Ok(await ButceleriOku(yil, ay));
    }

    [HttpPost("butceler")]
    public Task<IActionResult> ButceEkle(ButceIstegi istek) => ButceKaydet(null, istek);

    [HttpPut("butceler/{id:int}")]
    public Task<IActionResult> ButceDuzenle(int id, ButceIstegi istek) => ButceKaydet(id, istek);

    private async Task<IActionResult> ButceKaydet(int? id, ButceIstegi istek)
    {
        if (istek.Yil is < 1 or > 9999 || istek.Ay is < 1 or > 12)
            return BadRequest("Geçerli bir yıl ve ay seç.");
        if (istek.LimitTutar <= 0 || !ParaGecerli(istek.LimitTutar))
            return BadRequest("Bütçe sıfırdan büyük ve en fazla iki ondalık basamaklı olmalı.");
        if (istek.GelirGiderKategoriId is int kategoriId &&
            !await db.GelirGiderKategorileri.AnyAsync(k => k.GelirGiderKategoriId == kategoriId && k.IslemTuru == "Gider"))
            return BadRequest("Yalnızca gider kategorilerine bütçe eklenebilir.");

        var butce = id.HasValue ? await db.Butceler.FindAsync(id.Value) : new Butce { KullaniciId = db.KullaniciId };
        if (butce == null) return NotFound();
        butce.Ay = istek.Ay;
        butce.Yil = istek.Yil;
        butce.GelirGiderKategoriId = istek.GelirGiderKategoriId;
        butce.LimitTutar = istek.LimitTutar;
        if (!id.HasValue) db.Butceler.Add(butce);
        return await DegisiklikleriKaydet(id.HasValue ? null : () => butce.ButceId,
            "Bu ay için aynı kapsamda bir bütçe var. Listeden seçip düzenle.");
    }

    [HttpDelete("butceler/{id:int}")]
    public async Task<IActionResult> ButceSil(int id)
    {
        var butce = await db.Butceler.FindAsync(id);
        if (butce == null) return NotFound();
        db.Butceler.Remove(butce);
        return await DegisiklikleriKaydet();
    }

    private async Task<List<BirikimOzeti>> BirikimleriOku(List<HesapOzeti> hesaplar)
    {
        var hedefler = await db.BirikimHedefleri.AsNoTracking().OrderBy(h => h.HedefAdi).ToListAsync();
        return PlanSorgulari.Birikimler(hedefler, hesaplar);
    }

    [HttpGet("birikimler")]
    public async Task<IActionResult> Birikimler() => Ok(await BirikimleriOku(await HesaplariOku()));

    [HttpPost("birikimler")]
    public Task<IActionResult> BirikimEkle(BirikimIstegi istek) => BirikimKaydet(null, istek);

    [HttpPut("birikimler/{id:int}")]
    public Task<IActionResult> BirikimDuzenle(int id, BirikimIstegi istek) => BirikimKaydet(id, istek);

    private async Task<IActionResult> BirikimKaydet(int? id, BirikimIstegi istek)
    {
        string ad = istek.HedefAdi.Trim();
        if (ad.Length is 0 or > 100) return BadRequest("Hedef adı 1 ile 100 karakter arasında olmalı.");
        if (istek.HedefTutar <= 0 || !ParaGecerli(istek.HedefTutar))
            return BadRequest("Hedef tutarı sıfırdan büyük ve en fazla iki ondalık basamaklı olmalı.");
        if (istek.HedefTarihi is DateOnly tarih && (tarih.Year < 1753 || tarih.Year > 9998))
            return BadRequest("Geçerli bir hedef tarihi seç.");
        if (!await db.FinansHesaplari.AnyAsync(a => a.FinansHesabiId == istek.FinansHesabiId))
            return BadRequest("Geçerli bir birikim hesabı seç.");

        var hedef = id.HasValue ? await db.BirikimHedefleri.FindAsync(id.Value) : new BirikimHedefi { HedefAdi = ad };
        if (hedef == null) return NotFound();
        hedef.HedefAdi = ad;
        hedef.HedefTutar = istek.HedefTutar;
        hedef.FinansHesabiId = istek.FinansHesabiId;
        hedef.HedefTarihi = istek.HedefTarihi;
        if (!id.HasValue) db.BirikimHedefleri.Add(hedef);
        return await DegisiklikleriKaydet(id.HasValue ? null : () => hedef.BirikimHedefiId,
            "Bu hesap başka bir hedefe bağlı. Farklı bir hesap seç.");
    }

    [HttpDelete("birikimler/{id:int}")]
    public async Task<IActionResult> BirikimSil(int id)
    {
        var hedef = await db.BirikimHedefleri.FindAsync(id);
        if (hedef == null) return NotFound();
        db.BirikimHedefleri.Remove(hedef);
        return await DegisiklikleriKaydet();
    }
}
