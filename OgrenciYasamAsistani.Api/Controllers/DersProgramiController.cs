using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciYasamAsistani.Api.Data;
using OgrenciYasamAsistani.Api.Models;
using System.Data;

namespace OgrenciYasamAsistani.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/dersprogrami")]
public class DersProgramiController(AppDbContext db) : ControllerBase
{
    // Haftalık program ile ana sayfa aynı satırları kullanır.
    private async Task<List<ProgramSatiri>> Liste(int donemId, DayOfWeek? gun = null)
    {
        var sorgu = db.DersProgramlari.AsNoTracking().Where(p => p.Ders.DonemId == donemId);
        if (gun.HasValue) sorgu = sorgu.Where(p => p.Gun == gun);
        return await sorgu.OrderBy(p => p.Gun == DayOfWeek.Sunday ? 7 : (int)p.Gun)
            .ThenBy(p => p.BaslangicSaati)
            .Select(p => new ProgramSatiri(p.DersProgramiId, p.DersId, p.Ders.DersAdi,
                p.Gun, p.BaslangicSaati, p.BitisSaati, p.Derslik)).ToListAsync();
    }

    [HttpGet]
    public async Task<IActionResult> Haftalik([FromQuery] int donemId)
    {
        if (donemId <= 0) return BadRequest("Bir dönem seç.");
        return Ok(await Liste(donemId));
    }

    [HttpGet("gunluk")]
    public async Task<IActionResult> Gunluk([FromQuery] DateOnly tarih)
    {
        if (tarih == default) return BadRequest("Tarih gerekli.");
        var donem = await db.Donemler.AsNoTracking().SingleOrDefaultAsync(d => d.AktifMi);
        var dersler = donem == null ? new List<ProgramSatiri>() : await Liste(donem.DonemId, tarih.DayOfWeek);
        return Ok(new { DonemAdi = donem?.DonemAdi, Dersler = dersler });
    }

    [HttpPost]
    public Task<IActionResult> Ekle(ProgramIstegi istek) => Kaydet(null, istek);

    [HttpPut("{id:int}")]
    public Task<IActionResult> Duzenle(int id, ProgramIstegi istek) => Kaydet(id, istek);

    private async Task<IActionResult> Kaydet(int? id, ProgramIstegi istek)
    {
        if (istek.Gun is not DayOfWeek gun || !Enum.IsDefined(gun))
            return BadRequest("Geçerli bir gün seç.");
        if (istek.BaslangicSaati is not TimeOnly bas || istek.BitisSaati is not TimeOnly son ||
            bas >= son || bas.Ticks % TimeSpan.TicksPerMinute != 0 || son.Ticks % TimeSpan.TicksPerMinute != 0)
            return BadRequest("Saatleri dakika olarak gir. Bitiş başlangıçtan sonra olmalı.");

        // Eşzamanlı iki kayıt aynı boş saat aralığını kullanamasın.
        await using var islem = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var ders = await db.Dersler.FindAsync(istek.DersId);
        if (ders?.DonemId == null) return BadRequest("Önce Dersler ekranından derse dönem ata.");

        var satir = id.HasValue ? await db.DersProgramlari.FindAsync(id.Value) : new DersProgrami();
        if (satir == null) return NotFound();
        // 10.00'da biten ders ile 10.00'da başlayan ders çakışmaz.
        bool cakisma = await db.DersProgramlari.AnyAsync(p =>
            p.DersProgramiId != id && p.Ders.DonemId == ders.DonemId && p.Gun == gun &&
            p.BaslangicSaati < son && bas < p.BitisSaati);
        if (cakisma) return Conflict("Bu dönemde aynı gün ve saatte başka bir ders var.");

        satir.DersId = ders.DersId;
        satir.Gun = gun;
        satir.BaslangicSaati = bas;
        satir.BitisSaati = son;
        satir.Derslik = string.IsNullOrWhiteSpace(istek.Derslik) ? null : istek.Derslik.Trim();
        if (!id.HasValue) db.DersProgramlari.Add(satir);
        await db.SaveChangesAsync();
        await islem.CommitAsync();
        return id.HasValue ? NoContent() : StatusCode(201, new { satir.DersProgramiId });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Sil(int id)
    {
        var satir = await db.DersProgramlari.FindAsync(id);
        if (satir == null) return NotFound();
        db.DersProgramlari.Remove(satir);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private record ProgramSatiri(int DersProgramiId, int DersId, string DersAdi, DayOfWeek Gun,
        TimeOnly BaslangicSaati, TimeOnly BitisSaati, string? Derslik);
}
