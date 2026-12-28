using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciYasamAsistani.Api.Data;
using OgrenciYasamAsistani.Api.Models;

namespace OgrenciYasamAsistani.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/donemler")]
public class DonemlerController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public Task<List<Donem>> Listele() =>
        db.Donemler.AsNoTracking().OrderByDescending(d => d.DonemId).ToListAsync();

    [HttpPost]
    public Task<IActionResult> Ekle(DonemIstegi istek) => Kaydet(null, istek);

    [HttpPut("{id:int}/aktif")]
    public async Task<IActionResult> AktifYap(int id)
    {
        // İki güncelleme birlikte kaydedilir. Hata olursa eski seçim korunur.
        await using var islem = await db.Database.BeginTransactionAsync();
        if (!await db.Donemler.AnyAsync(d => d.DonemId == id)) return NotFound();
        await db.Donemler.Where(d => d.AktifMi)
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.AktifMi, false));
        int sonuc = await db.Donemler.Where(d => d.DonemId == id)
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.AktifMi, true));
        if (sonuc == 0) return NotFound();
        await islem.CommitAsync();
        return NoContent();
    }

    [HttpPut("{id:int}")]
    public Task<IActionResult> Duzenle(int id, DonemIstegi istek) => Kaydet(id, istek);

    private async Task<IActionResult> Kaydet(int? id, DonemIstegi istek)
    {
        string ad = istek.DonemAdi.Trim();
        if (await db.Donemler.AnyAsync(d => d.DonemAdi == ad && d.DonemId != id))
            return Conflict("Bu dönem zaten kayıtlı.");

        Donem donem;
        if (id is null)
        {
            donem = new Donem { DonemAdi = ad, KullaniciId = db.KullaniciId };
            db.Donemler.Add(donem);
        }
        else
        {
            var mevcut = await db.Donemler.SingleOrDefaultAsync(d => d.DonemId == id.Value);
            if (mevcut == null) return NotFound();
            donem = mevcut;
            donem.DonemAdi = ad;
        }

        try
        {
            await db.SaveChangesAsync();
            return id == null ? StatusCode(201, donem) : NoContent();
        }
        catch (DbUpdateException hata) when (hata.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 })
        {
            return Conflict("Bu dönem zaten kayıtlı.");
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Sil(int id)
    {
        var donem = await db.Donemler.SingleOrDefaultAsync(d => d.DonemId == id);
        if (donem == null) return NotFound();
        if (await db.Dersler.AnyAsync(d => d.DonemId == id))
            return Conflict("Önce bu dönemdeki dersleri başka bir döneme taşı veya dönemlerini kaldır.");

        db.Donemler.Remove(donem);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
