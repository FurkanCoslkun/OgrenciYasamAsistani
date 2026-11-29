using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciYasamAsistani.Api.Data;
using OgrenciYasamAsistani.Api.Models;

namespace OgrenciYasamAsistani.Api.Controllers
{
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
        public async Task<List<Ders>> GetDersler()
        {
            return await _context.Dersler
                .AsNoTracking() // Listeleme sırasında değişiklik takibi gerekmez.
                .OrderBy(ders => ders.DersId) // Dersleri kimlik numarasına göre sıralarız.
                .ToListAsync(); // Sorguyu çalıştırıp sonuçları liste olarak alırız.
        }

        [HttpPost]
        public async Task<ActionResult<Ders>> DersEkle(DersEklemeIstegi istek)
        {
            var ders = new Ders { DersAdi = istek.DersAdi.Trim() }; // Baştaki ve sondaki boşlukları temizler.

            _context.Dersler.Add(ders);        // EF Core'a bu dersin ekleneceğini bildirir.
            await _context.SaveChangesAsync(); // INSERT işlemini yapar. DersId burada belli olur.

            return StatusCode(201, ders);      // Oluşturulan kaydı kimliğiyle birlikte geri gönderir.
        }


    }
}