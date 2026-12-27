using Microsoft.EntityFrameworkCore;       
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using OgrenciYasamAsistani.Api.Models;

namespace OgrenciYasamAsistani.Api.Data    
{
    // Öğrencilerin ayrı hesapları olacak. Şimdilik farklı kullanıcı rolleri gerekmiyor.
    public class AppDbContext : IdentityUserContext<Kullanici, int>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) // Yapıcı metot, bağlantı ayarlarını alır.
            : base(options)
        {
        }

        public DbSet<Ders> Dersler => Set<Ders>(); // Ders kayıtlarını sorgulamak ve eklemek için kullanacağımız özellik.
        public DbSet<Gorev> Gorevler => Set<Gorev>();
        public DbSet<GorevTarihi> GorevTarihleri => Set<GorevTarihi>();
        public DbSet<Donem> Donemler => Set<Donem>();
        public DbSet<DevamsizlikKaydi> DevamsizlikKayitlari => Set<DevamsizlikKaydi>();
        public DbSet<DersProgrami> DersProgramlari => Set<DersProgrami>();
        public DbSet<DersKaynagi> DersKaynaklari => Set<DersKaynagi>();
        public DbSet<CalismaKaydi> CalismaKayitlari => Set<CalismaKaydi>();
        public DbSet<CalismaHedefi> CalismaHedefleri => Set<CalismaHedefi>();
        public DbSet<FinansHesabi> FinansHesaplari => Set<FinansHesabi>();
        public DbSet<GelirGiderKategori> GelirGiderKategorileri => Set<GelirGiderKategori>();
        public DbSet<GelirGiderIslemi> GelirGiderIslemleri => Set<GelirGiderIslemi>();
        public DbSet<HesapTransferi> HesapTransferleri => Set<HesapTransferi>();
        public DbSet<Butce> Butceler => Set<Butce>();
        public DbSet<BirikimHedefi> BirikimHedefleri => Set<BirikimHedefi>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // Önce Identity'nin tablolarını ve ilişkilerini kurar.

            var kullanici = modelBuilder.Entity<Kullanici>();
            kullanici.ToTable("Kullanicilar");
            kullanici.Property(k => k.Id).HasColumnName("KullaniciId");
            kullanici.Property(k => k.Email).IsRequired();
            // Identity e-postayı karşılaştırma için standart biçime dönüştürür.
            kullanici.Property(k => k.NormalizedEmail).IsRequired();
            kullanici.HasIndex(k => k.NormalizedEmail).IsUnique();

            modelBuilder.FinansTablolariniAyarla();
            modelBuilder.Entity<Donem>().HasIndex(d => d.DonemAdi).IsUnique();
            // Pasif dönem sayısı sınırsız, aktif dönem en fazla bir tane olabilir.
            modelBuilder.Entity<Donem>().HasIndex(d => d.AktifMi)
                .IsUnique().HasFilter("[AktifMi] = 1");

            var calisma = modelBuilder.Entity<CalismaKaydi>();
            calisma.HasOne(k => k.Ders).WithMany().HasForeignKey(k => k.DersId)
                .OnDelete(DeleteBehavior.Restrict);
            calisma.HasIndex(k => new { k.DersId, k.Tarih });
            calisma.ToTable(t => t.HasCheckConstraint("CK_Calisma_Sure", "[SureSaniye] BETWEEN 1 AND 86400"));

            var hedef = modelBuilder.Entity<CalismaHedefi>();
            hedef.HasOne(h => h.Ders).WithMany().HasForeignKey(h => h.DersId)
                .OnDelete(DeleteBehavior.Restrict);
            // Aynı ders ve hafta için ikinci bir hedef kaydı açılamaz.
            hedef.HasIndex(h => new { h.DersId, h.HaftaBaslangici }).IsUnique();
            hedef.ToTable(t => t.HasCheckConstraint("CK_Hedef_Dakika", "[HedefDakika] BETWEEN 1 AND 10080"));

            var program = modelBuilder.Entity<DersProgrami>();
            program.HasOne(p => p.Ders).WithMany().HasForeignKey(p => p.DersId)
                .OnDelete(DeleteBehavior.Restrict);
            program.HasIndex(p => new { p.Gun, p.BaslangicSaati });
            program.ToTable(t => t.HasCheckConstraint("CK_Program_GunSaat",
                "[Gun] BETWEEN 0 AND 6 AND [BaslangicSaati] < [BitisSaati]"));
            modelBuilder.Entity<DersKaynagi>().HasOne(k => k.Ders).WithMany()
                .HasForeignKey(k => k.DersId).OnDelete(DeleteBehavior.Restrict);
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
