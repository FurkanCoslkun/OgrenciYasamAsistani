using Microsoft.EntityFrameworkCore;       
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using System.Security.Claims;
using OgrenciYasamAsistani.Api.Models;

namespace OgrenciYasamAsistani.Api.Data    
{
    // Öğrencilerin ayrı hesapları olacak. Şimdilik farklı kullanıcı rolleri gerekmiyor.
    public class AppDbContext : IdentityUserContext<Kullanici, int>
    {
        private readonly IHttpContextAccessor _http;

        public AppDbContext(DbContextOptions<AppDbContext> options, IHttpContextAccessor http)
            : base(options)
        {
            _http = http;
        }

        // İstemcinin gönderdiği numarayı kullanmayız. Kimliği doğrulanmış oturum belirleyicidir.
        public int KullaniciId => int.TryParse(_http.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var id) && id > 0 ? id : throw new InvalidOperationException("Kullanıcı oturumu bulunamadı.");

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
            var donem = modelBuilder.Entity<Donem>();
            donem.HasOne<Kullanici>().WithMany().HasForeignKey(d => d.KullaniciId)
                .OnDelete(DeleteBehavior.Restrict);
            donem.HasIndex(d => new { d.KullaniciId, d.DonemAdi }).IsUnique();
            // Her öğrencinin kendi aktif dönemi olabilir.
            donem.HasIndex(d => d.KullaniciId).IsUnique().HasFilter("[AktifMi] = 1");
            donem.HasQueryFilter(d => d.KullaniciId == KullaniciId);

            var ders = modelBuilder.Entity<Ders>();
            ders.HasOne<Kullanici>().WithMany().HasForeignKey(d => d.KullaniciId)
                .OnDelete(DeleteBehavior.Restrict);
            // Ders ile dönem aynı öğrenciye ait olmalı. Dönem seçimi isteğe bağlıdır.
            ders.HasOne(d => d.Donem).WithMany()
                .HasForeignKey(d => new { d.DonemId, d.KullaniciId })
                .HasPrincipalKey(d => new { d.DonemId, d.KullaniciId })
                .OnDelete(DeleteBehavior.Restrict);
            ders.HasQueryFilter(d => d.KullaniciId == KullaniciId);

            // Dersle ilişkili kayıtlar için aynı kullanıcı numarasını tekrar saklamayız.
            modelBuilder.Entity<DersProgrami>().HasQueryFilter(p => p.Ders.KullaniciId == KullaniciId);
            modelBuilder.Entity<DersKaynagi>().HasQueryFilter(k => k.Ders.KullaniciId == KullaniciId);
            modelBuilder.Entity<DevamsizlikKaydi>().HasQueryFilter(k => k.Ders.KullaniciId == KullaniciId);
            modelBuilder.Entity<CalismaKaydi>().HasQueryFilter(k => k.Ders.KullaniciId == KullaniciId);
            modelBuilder.Entity<CalismaHedefi>().HasQueryFilter(h => h.Ders.KullaniciId == KullaniciId);

            var gorev = modelBuilder.Entity<Gorev>();
            gorev.HasOne<Kullanici>().WithMany().HasForeignKey(g => g.KullaniciId)
                .OnDelete(DeleteBehavior.Restrict);
            // Veritabanı da görevin başka bir öğrencinin dersine bağlanmasını engeller.
            gorev.HasOne(g => g.Ders).WithMany()
                .HasForeignKey(g => new { g.DersId, g.KullaniciId })
                .HasPrincipalKey(d => new { d.DersId, d.KullaniciId })
                .OnDelete(DeleteBehavior.Restrict);
            gorev.HasQueryFilter(g => g.KullaniciId == KullaniciId);
            modelBuilder.Entity<GorevTarihi>().HasQueryFilter(t => t.Gorev.KullaniciId == KullaniciId);

            // Tüm ekranlar ve ana sayfa özetleri aynı filtrelerden geçer.
            modelBuilder.Entity<FinansHesabi>().HasQueryFilter(h => h.KullaniciId == KullaniciId);
            modelBuilder.Entity<GelirGiderKategori>().HasQueryFilter(k =>
                k.KullaniciId == null || k.KullaniciId == KullaniciId);
            modelBuilder.Entity<Butce>().HasQueryFilter(b => b.KullaniciId == KullaniciId);
            modelBuilder.Entity<GelirGiderIslemi>().HasQueryFilter(i => i.FinansHesabi.KullaniciId == KullaniciId);
            modelBuilder.Entity<BirikimHedefi>().HasQueryFilter(h => h.FinansHesabi.KullaniciId == KullaniciId);
            modelBuilder.Entity<HesapTransferi>().HasQueryFilter(t =>
                t.KaynakHesap.KullaniciId == KullaniciId && t.HedefHesap.KullaniciId == KullaniciId);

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
