using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciYasamAsistani.Api.Data;
using OgrenciYasamAsistani.Api.Models;

namespace OgrenciYasamAsistani.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/derskaynaklari")]
public class DersKaynaklariController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Liste([FromQuery] int dersId)
    {
        if (dersId <= 0) return BadRequest("Bir ders seç.");
        return Ok(await db.DersKaynaklari.AsNoTracking().Where(k => k.DersId == dersId)
            .OrderBy(k => k.Baslik).ThenBy(k => k.DersKaynagiId)
            .Select(k => new { k.DersKaynagiId, k.DersId, k.Baslik, k.KaynakTuru, k.Icerik })
            .ToListAsync());
    }

    [HttpPost]
    public Task<IActionResult> Ekle(KaynakIstegi istek) => Kaydet(null, istek);

    [HttpPut("{id:int}")]
    public Task<IActionResult> Duzenle(int id, KaynakIstegi istek) => Kaydet(id, istek);

    private async Task<IActionResult> Kaydet(int? id, KaynakIstegi istek)
    {
        string icerik = istek.Icerik.Trim();
        if (istek.KaynakTuru is not ("Not" or "PDF" or "Video" or "Web"))
            return BadRequest("Geçerli bir kaynak türü seç.");
        if (istek.KaynakTuru != "Not")
        {
            bool web = Uri.TryCreate(icerik, UriKind.Absolute, out var url) &&
                url.Scheme is "https" or "http" && !string.IsNullOrEmpty(url.Host);
            // Dosya istemcinin bilgisayarında kalır. API bağlantı veya yol saklar.
            bool pdf = istek.KaynakTuru == "PDF" && Path.IsPathFullyQualified(icerik)
                && char.IsAsciiLetter(icerik[0]) && icerik[1] == ':' &&
                !icerik[2..].Contains(':') && icerik.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase);
            if (!web && !pdf) return BadRequest("HTTP/HTTPS bağlantısı gir veya PDF türünde yerel bir PDF seç.");
        }

        if (!await db.Dersler.AnyAsync(d => d.DersId == istek.DersId)) return BadRequest("Ders bulunamadı.");
        var kaynak = id.HasValue ? await db.DersKaynaklari.FindAsync(id.Value)
            : new DersKaynagi { Baslik = "", KaynakTuru = "", Icerik = "" };
        if (kaynak == null) return NotFound();
        kaynak.DersId = istek.DersId;
        kaynak.Baslik = istek.Baslik.Trim();
        kaynak.KaynakTuru = istek.KaynakTuru;
        kaynak.Icerik = icerik;
        if (!id.HasValue) db.DersKaynaklari.Add(kaynak);
        await db.SaveChangesAsync();
        return id.HasValue ? NoContent() : StatusCode(201, new { kaynak.DersKaynagiId });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Sil(int id)
    {
        var kaynak = await db.DersKaynaklari.FindAsync(id);
        if (kaynak == null) return NotFound();
        db.DersKaynaklari.Remove(kaynak);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
