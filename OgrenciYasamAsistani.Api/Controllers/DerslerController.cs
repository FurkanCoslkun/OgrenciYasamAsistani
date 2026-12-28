using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciYasamAsistani.Api.Data;
using OgrenciYasamAsistani.Api.Models;

namespace OgrenciYasamAsistani.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/dersler")] // Tarayıcıdan erişeceğimiz adres.
    public class DerslerController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DerslerController(AppDbContext context)
        {
            _context = context; // Program.cs'te tanıttığımız AppDbContext'i alırız.
        }

        [HttpGet] // Bu metot GET isteği geldiğinde çalışır.
        public async Task<IActionResult> GetDersler([FromQuery] int? donemId)
        {
            var dersler = _context.Dersler.AsNoTracking();
            if (donemId.HasValue)
                dersler = dersler.Where(d => d.DonemId == donemId);

            return Ok(await dersler.OrderBy(d => d.DersId).Select(d => new
            {
                d.DersId, d.DersAdi, d.DonemId, d.DevamsizlikLimiti,
                DonemAdi = d.Donem == null ? null : d.Donem.DonemAdi
            }).ToListAsync());
        }

        [HttpPost]
        public Task<IActionResult> DersEkle(DersEklemeIstegi istek) => Kaydet(null, istek);

        [HttpPut("{id:int}")]
        public Task<IActionResult> DersDuzenle(int id, DersEklemeIstegi istek) => Kaydet(id, istek);

        private async Task<IActionResult> Kaydet(int? id, DersEklemeIstegi istek)
        {
            if (istek.DonemId.HasValue && !await _context.Donemler.AnyAsync(d => d.DonemId == istek.DonemId))
                return BadRequest("Seçilen dönem bulunamadı.");

            string ad = istek.DersAdi.Trim();
            if (await _context.Dersler.AnyAsync(d =>
                d.DonemId == istek.DonemId && d.DersAdi == ad && d.DersId != id))
                return Conflict("Aynı dönemde bu isimle bir ders zaten var.");

            var ders = id.HasValue
                ? await _context.Dersler.SingleOrDefaultAsync(d => d.DersId == id.Value)
                : new Ders { DersAdi = ad, KullaniciId = _context.KullaniciId };
            if (ders == null) return NotFound();
            if (id.HasValue && ders.DonemId != istek.DonemId &&
                await _context.DersProgramlari.AnyAsync(p => p.DersId == id))
                return Conflict("Dönemi değiştirmeden önce bu dersin programdaki saatlerini kaldır.");
            ders.DersAdi = ad;
            ders.DonemId = istek.DonemId;
            ders.DevamsizlikLimiti = istek.DevamsizlikLimiti;
            if (id == null) _context.Dersler.Add(ders);
            await _context.SaveChangesAsync();
            return id == null ? StatusCode(201, ders) : NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DersSil(int id)
        {
            var ders = await _context.Dersler.SingleOrDefaultAsync(d => d.DersId == id);
            if (ders == null) return NotFound();
            if (await _context.Gorevler.AnyAsync(g => g.DersId == id) ||
                await _context.DevamsizlikKayitlari.AnyAsync(k => k.DersId == id))
                return Conflict("Görevi veya devamsızlık kaydı olan ders silinemez.");

            if (await _context.DersProgramlari.AnyAsync(p => p.DersId == id) ||
                await _context.DersKaynaklari.AnyAsync(k => k.DersId == id))
                return Conflict("Programda yer alan veya kaynağı olan ders silinemez.");

            if (await _context.CalismaKayitlari.AnyAsync(k => k.DersId == id) ||
                await _context.CalismaHedefleri.AnyAsync(h => h.DersId == id))
                return Conflict("Çalışma kaydı veya haftalık hedefi olan ders silinemez.");

            _context.Dersler.Remove(ders);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
