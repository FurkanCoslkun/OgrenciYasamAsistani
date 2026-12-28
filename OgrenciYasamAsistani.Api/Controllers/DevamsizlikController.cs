using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciYasamAsistani.Api.Data;
using OgrenciYasamAsistani.Api.Models;

namespace OgrenciYasamAsistani.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/devamsizlik")]
public class DevamsizlikController(AppDbContext db) : ControllerBase
{
    [HttpGet("ozet")]
    public async Task<IActionResult> Ozet()
    {
        // SQL karşılığı GROUP BY DersId ve SUM(DersSaati). Toplamı ayrıca saklamıyoruz.
        var toplamlar = db.DevamsizlikKayitlari.GroupBy(k => k.DersId)
            .Select(grup => new { DersId = grup.Key, Saat = grup.Sum(k => (long)k.DersSaati) });

        // LEFT JOIN sayesinde hiç devamsızlığı olmayan dersler de görünür.
        var sorgu = from ders in db.Dersler.AsNoTracking()
                    join toplam in toplamlar on ders.DersId equals toplam.DersId into eslesen
                    from kayit in eslesen.DefaultIfEmpty()
                    let kullanilan = (long?)kayit.Saat ?? 0
                    orderby ders.DersAdi, ders.DersId
                    select new
                    {
                        ders.DersId, ders.DersAdi, ders.DonemId, ders.DevamsizlikLimiti,
                        DonemAdi = ders.Donem == null ? null : ders.Donem.DonemAdi,
                        Kullanilan = kullanilan,
                        // Limit boşsa kalan da boş kalır. Negatif değer aşım miktarını gösterir.
                        Kalan = ders.DevamsizlikLimiti - kullanilan
                    };
        return Ok(await sorgu.ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Gecmis([FromQuery] int dersId)
    {
        if (!await db.Dersler.AnyAsync(d => d.DersId == dersId)) return NotFound();
        return Ok(await db.DevamsizlikKayitlari.AsNoTracking()
            .Where(k => k.DersId == dersId)
            .OrderByDescending(k => k.Tarih).ThenByDescending(k => k.DevamsizlikKaydiId)
            .Select(k => new { k.DevamsizlikKaydiId, k.DersId, k.Tarih, k.DersSaati })
            .ToListAsync());
    }

    [HttpPost]
    public Task<IActionResult> Ekle(DevamsizlikIstegi istek) => Kaydet(null, istek);

    [HttpPut("{id:int}")]
    public Task<IActionResult> Duzenle(int id, DevamsizlikIstegi istek) => Kaydet(id, istek);

    private async Task<IActionResult> Kaydet(int? id, DevamsizlikIstegi istek)
    {
        if (istek.Tarih == default || istek.Tarih > DateOnly.FromDateTime(DateTime.Today))
            return BadRequest("Bugünü veya geçmiş bir tarihi seç.");
        if (!await db.Dersler.AnyAsync(d => d.DersId == istek.DersId))
            return BadRequest("Ders bulunamadı.");

        var kayit = id.HasValue ? await db.DevamsizlikKayitlari.FindAsync(id.Value) : new DevamsizlikKaydi();
        if (kayit == null) return NotFound();
        kayit.DersId = istek.DersId;
        kayit.Tarih = istek.Tarih;
        kayit.DersSaati = istek.DersSaati;
        if (id == null) db.DevamsizlikKayitlari.Add(kayit);
        await db.SaveChangesAsync();
        return id == null ? StatusCode(201, kayit) : NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Sil(int id)
    {
        var kayit = await db.DevamsizlikKayitlari.FindAsync(id);
        if (kayit == null) return NotFound();
        db.DevamsizlikKayitlari.Remove(kayit);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
