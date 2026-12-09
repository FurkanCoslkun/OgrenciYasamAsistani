using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciYasamAsistani.Api.Data;
using OgrenciYasamAsistani.Api.Models;

namespace OgrenciYasamAsistani.Api.Controllers
{
    [ApiController]
    [Route("api/gorevler")]
    public class GorevlerController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GorevlerController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> GorevEkle(GorevEklemeIstegi istek, CancellationToken iptal)
        {
            if (istek.DersId is int dersId &&
                !await _context.Dersler.AnyAsync(ders => ders.DersId == dersId, iptal))
            {
                return BadRequest("Seçilen ders bulunamadı.");
            }

            var gorev = new Gorev { Baslik = istek.Baslik.Trim(), DersId = istek.DersId };

            // Aynı tarih birden fazla gönderilirse o gün için tek kayıt oluşturur.
            foreach (var tarih in istek.Tarihler.Distinct())
            {
                gorev.Tarihler.Add(new GorevTarihi { Tarih = tarih });
            }

            _context.Gorevler.Add(gorev);
            await _context.SaveChangesAsync(iptal); // Başlığı ve günleri birlikte kaydeder.

            return StatusCode(StatusCodes.Status201Created, new
            {
                gorev.GorevId,
                gorev.Baslik,
                TarihSayisi = gorev.Tarihler.Count
            });
        }
    }
}
