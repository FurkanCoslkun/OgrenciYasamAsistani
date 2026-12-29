using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciYasamAsistani.Api.Data;
using OgrenciYasamAsistani.Api.Models;
using System.Data;

namespace OgrenciYasamAsistani.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/gorevler")]
    public class GorevlerController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GorevlerController(AppDbContext context)
        {
            _context = context;
        }

        // Günlük, haftalık ve filtreli listeler aynı sorguyu kullanır.
        // ToListAsync çağrılana kadar sorgu çalışmaz, tarih filtreleri SQL'e eklenir.
        private IQueryable<GorevListeSatiri> GorevSatirlari()
        {
            return from tarih in _context.GorevTarihleri.AsNoTracking()
                   join gorev in _context.Gorevler on tarih.GorevId equals gorev.GorevId
                   select new GorevListeSatiri
                   {
                       GorevTarihiId = tarih.GorevTarihiId,
                       GorevId = gorev.GorevId,
                       Baslik = gorev.Baslik,
                       Tarih = tarih.Tarih,
                       TamamlandiMi = tarih.TamamlandiMi,
                       DersId = gorev.DersId,
                       // Ders ilişkisi isteğe bağlı olduğu için EF Core LEFT JOIN kullanır.
                       DersAdi = gorev.Ders == null ? null : gorev.Ders.DersAdi
                   };
        }

        [HttpGet("gunluk")]
        public async Task<IActionResult> GunlukGorevler(
            [FromQuery] DateOnly? tarih,
            CancellationToken iptal)
        {
            // Tarih gönderilmediyse 400 Bad Request döndürür.
            if (tarih is null)
                return BadRequest("Geçerli bir tarih gönder.");

            var kayitlar = await GorevSatirlari()
                .Where(g => g.Tarih == tarih.Value)
                .OrderBy(g => g.TamamlandiMi) // Bekleyen görevler önce gelir.
                .ThenBy(g => g.GorevId)
                .ToListAsync(iptal);

            return Ok(kayitlar); // O gün görev yoksa boş liste döner.
        }

        [HttpGet("liste")]
        public async Task<IActionResult> Gorevlerim([FromQuery] string filtre, CancellationToken iptal)
        {
            var bugun = DateOnly.FromDateTime(DateTime.Today);
            var sorgu = GorevSatirlari();

            switch (filtre)
            {
                case "gecikenler":
                    sorgu = sorgu.Where(g => g.Tarih < bugun && !g.TamamlandiMi);
                    break;
                case "bugun":
                    // Bugün tamamlanan görevler de görünür, böylece işlem geri alınabilir.
                    sorgu = sorgu.Where(g => g.Tarih == bugun);
                    break;
                case "yaklasanlar":
                    var sonGun = bugun.AddDays(7);
                    sorgu = sorgu.Where(g => g.Tarih > bugun && g.Tarih <= sonGun && !g.TamamlandiMi);
                    break;
                default:
                    return BadRequest("Geçerli filtreler: gecikenler, bugun, yaklasanlar.");
            }

            return Ok(await sorgu.OrderBy(g => g.Tarih)
                .ThenBy(g => g.TamamlandiMi)
                .ThenBy(g => g.GorevId)
                .ToListAsync(iptal));
        }

        [HttpGet("takvim-ozeti")]
        public async Task<IActionResult> TakvimOzeti(
            [FromQuery] DateOnly? baslangic,
            [FromQuery] DateOnly? bitis,
            CancellationToken iptal)
        {
            if (baslangic is null || bitis is null)
                return BadRequest("Başlangıç ve bitiş tarihlerini gönder.");

            if (baslangic.Value > bitis.Value)
                return BadRequest("Başlangıç tarihi bitiş tarihinden sonra olamaz.");

            // İlk ve son gün dahil. SQL'deki GROUP BY ile her tarih için tek satır döner.
            var gunler = await _context.GorevTarihleri
                .AsNoTracking()
                .Where(g => g.Tarih >= baslangic.Value && g.Tarih <= bitis.Value)
                .GroupBy(g => g.Tarih)
                .OrderBy(grup => grup.Key)
                .Select(grup => new
                {
                    Tarih = grup.Key,
                    ToplamGorev = grup.Count(),
                    TamamlananGorev = grup.Count(g => g.TamamlandiMi)
                })
                .ToListAsync(iptal);

            return Ok(gunler); // Görev bulunmayan günler listede yer almaz.
        }

        [HttpGet("haftalik")]
        public async Task<IActionResult> HaftalikGorevler(
            [FromQuery] DateOnly? pazartesi,
            CancellationToken iptal)
        {
            // Haftanın başlangıcı için geçerli bir pazartesi bekler.
            if (pazartesi is null ||
                pazartesi.Value.DayOfWeek != DayOfWeek.Monday ||
                pazartesi.Value > DateOnly.MaxValue.AddDays(-7))
            {
                return BadRequest("Geçerli bir pazartesi tarihi gönder.");
            }

            var baslangic = pazartesi.Value;
            var bitis = baslangic.AddDays(7);

            var kayitlar = await GorevSatirlari()
                .Where(g => g.Tarih >= baslangic && g.Tarih < bitis)
                .OrderBy(g => g.Tarih)
                .ThenBy(g => g.GorevId)
                .ToListAsync(iptal);



            return Ok(kayitlar); // Listeyi 200 OK yanıtıyla gönderir.
        }

        [HttpPut("{gorevId:int}/baslik")]
        public async Task<IActionResult> GorevBasligiGuncelle(
            int gorevId,
            GorevBaslikIstegi istek,
            CancellationToken iptal)
        {
            // Başlık tüm günlerde ortak olduğu için görevi GorevId ile buluruz.
            var gorev = await _context.Gorevler
                .FirstOrDefaultAsync(g => g.GorevId == gorevId, iptal);

            if (gorev is null)
                return NotFound("Görev bulunamadı.");

            gorev.Baslik = istek.Baslik.Trim(); // Baştaki ve sondaki boşlukları temizler.
            await _context.SaveChangesAsync(iptal); // Sadece görevin başlığını günceller.

            return NoContent(); // 204: Güncelleme başarılı.
        }

        [HttpPut("tarihler/{gorevTarihiId:int}/durum")]
        public async Task<IActionResult> GorevDurumuGuncelle(
            int gorevTarihiId,
            GorevDurumIstegi istek,
            CancellationToken iptal)
        {
            // Aynı görevin diğer günlerini etkilememek için tarih kaydının kimliğini kullanırız.
            var gorevTarihi = await _context.GorevTarihleri
                .FirstOrDefaultAsync(g => g.GorevTarihiId == gorevTarihiId, iptal);

            if (gorevTarihi == null)
                return NotFound("Görev tarihi bulunamadı.");

            gorevTarihi.TamamlandiMi = istek.TamamlandiMi;
            await _context.SaveChangesAsync(iptal); // EF Core değişen durumu SQL Server'a kaydeder.

            return NoContent(); // 204: Güncelleme başarılı.
        }

        [HttpDelete("tarihler/{gorevTarihiId:int}")]
        public async Task<IActionResult> GorevTarihiSil(int gorevTarihiId, CancellationToken iptal)
        {
            // İki silme isteği aynı anda gelse bile görev tarihsiz kalmasın.
            await using var islem = await _context.Database
                .BeginTransactionAsync(IsolationLevel.Serializable, iptal);

            var tarih = await _context.GorevTarihleri
                .FirstOrDefaultAsync(t => t.GorevTarihiId == gorevTarihiId, iptal);

            if (tarih is null)
                return NotFound("Görev tarihi bulunamadı.");

            // Aynı görevin seçilen gün dışında başka bir tarihi var mı?
            bool baskaTarihVar = await _context.GorevTarihleri.AnyAsync(
                t => t.GorevId == tarih.GorevId && t.GorevTarihiId != gorevTarihiId, iptal);

            if (!baskaTarihVar)
                return Conflict("Bu görevin tek tarihi kaldı. Son tarih tek başına silinemez.");

            _context.GorevTarihleri.Remove(tarih); // Yalnızca seçilen günü silmek üzere işaretler.
            await _context.SaveChangesAsync(iptal); // SQL Server'a DELETE komutunu gönderir.
            await islem.CommitAsync(iptal); // Silme işlemini kalıcı hale getirir.

            return NoContent();
        }

        [HttpDelete("{gorevId:int}")]
        public async Task<IActionResult> GorevSil(int gorevId, CancellationToken iptal)
        {
            // Aynı başlığa sahip görevler olabilir. Silinecek görevi kimliğiyle buluruz.
            var gorev = await _context.Gorevler
                .FirstOrDefaultAsync(g => g.GorevId == gorevId, iptal);

            if (gorev is null)
                return NotFound("Görev bulunamadı.");

            _context.Gorevler.Remove(gorev); // Ana görevi silmek üzere işaretler.
            // SQL Server, ON DELETE CASCADE sayesinde bu görevin tüm tarihlerini de siler.
            await _context.SaveChangesAsync(iptal);

            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> GorevEkle(GorevEklemeIstegi istek, CancellationToken iptal)
        {
            if (istek.DersId is int dersId &&
                !await _context.Dersler.AnyAsync(ders => ders.DersId == dersId, iptal))
            {
                return BadRequest("Seçilen ders bulunamadı.");
            }

            var gorev = new Gorev
            {
                KullaniciId = _context.KullaniciId, // Sahibi giriş yapan kullanıcıdır.
                Baslik = istek.Baslik.Trim(),
                DersId = istek.DersId
            };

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
