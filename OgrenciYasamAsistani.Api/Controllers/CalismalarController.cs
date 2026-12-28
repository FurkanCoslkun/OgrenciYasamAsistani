using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using OgrenciYasamAsistani.Api.Data;
using OgrenciYasamAsistani.Api.Models;

namespace OgrenciYasamAsistani.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/calismalar")]
public class CalismalarController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Kayitlar(int dersId)
    {
        return Ok(await db.CalismaKayitlari.AsNoTracking()
            .Where(k => k.DersId == dersId)
            .OrderByDescending(k => k.Tarih).ThenByDescending(k => k.CalismaKaydiId)
            .Select(k => new { k.CalismaKaydiId, k.Tarih, k.SureSaniye }).ToListAsync());
    }

    [HttpPost]
    public Task<IActionResult> Ekle(CalismaIstegi istek) => Kaydet(null, istek);

    [HttpPut("{id:int}")]
    public Task<IActionResult> Guncelle(int id, CalismaIstegi istek) => Kaydet(id, istek);

    private async Task<IActionResult> Kaydet(int? id, CalismaIstegi istek)
    {
        if (istek.Tarih == default || istek.Tarih > DateOnly.FromDateTime(DateTime.Today))
            return BadRequest("Bugünü veya geçmiş bir tarihi seç.");
        if (istek.SureSaniye is < 1 or > 86400)
            return BadRequest("Çalışma süresi 1 saniye ile 24 saat arasında olmalı.");
        if (!await db.Dersler.AnyAsync(d => d.DersId == istek.DersId))
            return BadRequest("Ders bulunamadı.");

        var kayit = id.HasValue ? await db.CalismaKayitlari.FindAsync(id.Value) : new CalismaKaydi();
        if (kayit == null) return NotFound();
        kayit.DersId = istek.DersId;
        kayit.Tarih = istek.Tarih;
        kayit.SureSaniye = istek.SureSaniye;
        if (!id.HasValue) db.CalismaKayitlari.Add(kayit);
        await db.SaveChangesAsync();
        return id.HasValue ? NoContent() : StatusCode(201, new { kayit.CalismaKaydiId });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Sil(int id)
    {
        var kayit = await db.CalismaKayitlari.FindAsync(id);
        if (kayit == null) return NotFound();
        db.CalismaKayitlari.Remove(kayit);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // DayOfWeek pazar için 0 döndürür. Pazartesiden itibaren geçen gün sayısını çıkarırız.
    private static DateOnly Pazartesi(DateOnly tarih) =>
        tarih.AddDays(-(((int)tarih.DayOfWeek + 6) % 7));

    [HttpGet("haftalik")]
    public async Task<IActionResult> Haftalik(DateOnly tarih)
    {
        if (tarih == default) return BadRequest("Bir tarih seç.");
        var ilkGun = Pazartesi(tarih);
        var sonGun = DateOnly.FromDayNumber(Math.Min(ilkGun.DayNumber + 6, DateOnly.MaxValue.DayNumber));

        // Toplamlar her seferinde gerçek kayıtlardan hesaplanır. Düzenleme ve silme anında yansır.
        var hafta = db.CalismaKayitlari.Where(k => k.Tarih >= ilkGun && k.Tarih <= sonGun);
        var hedefler = db.CalismaHedefleri.Where(h => h.HaftaBaslangici == ilkGun);
        return Ok(await db.Dersler.AsNoTracking().OrderBy(d => d.DersAdi).ThenBy(d => d.DersId)
            .Select(d => new
            {
                d.DersId, d.DersAdi, DonemAdi = d.Donem == null ? null : d.Donem.DonemAdi,
                HedefId = hedefler.Where(h => h.DersId == d.DersId).Select(h => (int?)h.CalismaHedefiId).FirstOrDefault(),
                HedefDakika = hedefler.Where(h => h.DersId == d.DersId).Select(h => h.HedefDakika).FirstOrDefault(),
                GunSaniye = hafta.Where(k => k.DersId == d.DersId && k.Tarih == tarih).Sum(k => (long)k.SureSaniye),
                HaftaSaniye = hafta.Where(k => k.DersId == d.DersId).Sum(k => (long)k.SureSaniye)
            }).ToListAsync());
    }

    [HttpPost("hedefler")]
    public Task<IActionResult> HedefEkle(HedefIstegi istek) => HedefKaydet(null, istek);

    [HttpPut("hedefler/{id:int}")]
    public Task<IActionResult> HedefGuncelle(int id, HedefIstegi istek) => HedefKaydet(id, istek);

    private async Task<IActionResult> HedefKaydet(int? id, HedefIstegi istek)
    {
        if (istek.Tarih == default || istek.HedefDakika is < 1 or > 10080)
            return BadRequest("Hafta seç ve 1 dakika ile 168 saat arasında hedef gir.");
        if (!await db.Dersler.AnyAsync(d => d.DersId == istek.DersId))
            return BadRequest("Ders bulunamadı.");

        var hafta = Pazartesi(istek.Tarih);
        var hedef = await db.CalismaHedefleri.SingleOrDefaultAsync(h =>
            h.DersId == istek.DersId && h.HaftaBaslangici == hafta);
        if (id.HasValue && hedef?.CalismaHedefiId != id) return NotFound();
        if (!id.HasValue && hedef != null) return Conflict("Hedef zaten var. Listeyi yenileyip güncelle.");
        if (hedef == null)
        {
            hedef = new CalismaHedefi { DersId = istek.DersId, HaftaBaslangici = hafta };
            db.CalismaHedefleri.Add(hedef);
        }
        hedef.HedefDakika = istek.HedefDakika;
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException hata) when (hata.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Conflict("Bu hafta için hedef zaten kaydedildi. Listeyi yenile.");
        }
        return id.HasValue ? NoContent() : StatusCode(201, new { hedef.CalismaHedefiId });
    }

    [HttpDelete("hedefler/{id:int}")]
    public async Task<IActionResult> HedefSil(int id)
    {
        var hedef = await db.CalismaHedefleri.FindAsync(id);
        if (hedef == null) return NotFound();
        db.CalismaHedefleri.Remove(hedef);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
