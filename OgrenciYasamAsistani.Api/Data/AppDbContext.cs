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
        public DbSet<Donem> Donemler => Set<Donem>();
        public DbSet<DevamsizlikKaydi> DevamsizlikKayitlari => Set<DevamsizlikKaydi>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Donem>().HasIndex(d => d.DonemAdi).IsUnique();
            modelBuilder.Entity<Ders>().ToTable(t => t.HasCheckConstraint(
                "CK_Ders_Limit", "[DevamsizlikLimiti] >= 0"));

            var kayit = modelBuilder.Entity<DevamsizlikKaydi>();
            kayit.HasIndex(k => new { k.DersId, k.Tarih });
            kayit.ToTable(t => t.HasCheckConstraint("CK_Devamsizlik_Saat", "[DersSaati] > 0"));
            // Bir ders silinirse devamsızlık geçmişi kendiliğinden silinmesin.
            kayit.HasOne(k => k.Ders).WithMany().HasForeignKey(k => k.DersId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
