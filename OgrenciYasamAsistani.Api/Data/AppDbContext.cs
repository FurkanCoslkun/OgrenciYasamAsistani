using Microsoft.EntityFrameworkCore;       
using OgrenciYasamAsistani.Api.Models;     

namespace OgrenciYasamAsistani.Api.Data    
{
    public class AppDbContext : DbContext  // DbContext'ten veritabanını sorgulama ve kaydetme özelliklerini alırız.
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) // Yapıcı metot, bağlantı ayarlarını alır.
            : base(options) // Bu ayarları üst sınıf olan DbContext'e iletir.
        {
        }

        public DbSet<Ders> Dersler => Set<Ders>(); // Ders kayıtlarını sorgulamak ve eklemek için kullanacağımız özellik.
        public DbSet<Gorev> Gorevler => Set<Gorev>();
        public DbSet<GorevTarihi> GorevTarihleri => Set<GorevTarihi>();
    }
}
