using Microsoft.EntityFrameworkCore;
using OgrenciYasamAsistani.Api.Models;

namespace OgrenciYasamAsistani.Api.Data;

internal static class FinansModeli
{
    public static void FinansTablolariniAyarla(this ModelBuilder model)
    {
        var hesap = model.Entity<FinansHesabi>();
        hesap.Property(h => h.BaslangicBakiyesi).HasPrecision(18, 2);
        hesap.HasOne<Kullanici>().WithMany().HasForeignKey(h => h.KullaniciId).OnDelete(DeleteBehavior.Restrict);
        hesap.HasIndex(h => new { h.KullaniciId, h.HesapAdi }).IsUnique();
        hesap.ToTable(t => t.HasCheckConstraint("CK_Hesap_Tur", "[HesapTuru] IN ('Nakit', 'Banka')"));

        var kategori = model.Entity<GelirGiderKategori>();
        kategori.HasOne<Kullanici>().WithMany().HasForeignKey(k => k.KullaniciId).OnDelete(DeleteBehavior.Restrict);
        kategori.HasIndex(k => new { k.KullaniciId, k.IslemTuru, k.KategoriAdi }).IsUnique().HasFilter(null);
        kategori.ToTable(t => t.HasCheckConstraint("CK_Kategori_Tur", "[IslemTuru] IN ('Gelir', 'Gider')"));
        // Sabit kimlikler sayesinde sonraki migration'larda aynı kategoriler tekrar eklenmez.
        string[] gelirler = ["Burs", "Harçlık", "Maaş", "Yatırım getirisi", "Faiz geliri", "Freelance gelir", "Ek iş", "Diğer"];
        string[] giderler = ["Yemek", "Ulaşım", "Market", "Eğitim", "Eğlence", "Giyim", "Kira", "Faturalar", "Diğer"];
        kategori.HasData(gelirler.Select((ad, i) => new GelirGiderKategori
            { GelirGiderKategoriId = i + 1, KategoriAdi = ad, IslemTuru = "Gelir" }));
        kategori.HasData(giderler.Select((ad, i) => new GelirGiderKategori
            { GelirGiderKategoriId = i + 101, KategoriAdi = ad, IslemTuru = "Gider" }));

        var butce = model.Entity<Butce>();
        butce.Property(b => b.LimitTutar).HasPrecision(18, 2);
        butce.HasOne(b => b.Kategori).WithMany().HasForeignKey(b => b.GelirGiderKategoriId)
            .OnDelete(DeleteBehavior.Restrict);
        butce.HasOne<Kullanici>().WithMany().HasForeignKey(b => b.KullaniciId).OnDelete(DeleteBehavior.Restrict);
        // Her öğrenci aynı ayda bir genel bütçe ve kategori başına bir bütçe açabilir.
        butce.HasIndex(b => new { b.KullaniciId, b.Yil, b.Ay, b.GelirGiderKategoriId }).IsUnique().HasFilter(null);
        butce.ToTable(t => t.HasCheckConstraint("CK_Butce_AyLimit",
            "[Yil] BETWEEN 1 AND 9999 AND [Ay] BETWEEN 1 AND 12 AND [LimitTutar] > 0"));

        var hedef = model.Entity<BirikimHedefi>();
        hedef.Property(h => h.HedefTutar).HasPrecision(18, 2);
        hedef.HasOne(h => h.FinansHesabi).WithMany().HasForeignKey(h => h.FinansHesabiId)
            .OnDelete(DeleteBehavior.Restrict);
        hedef.HasIndex(h => h.FinansHesabiId).IsUnique();
        hedef.ToTable(t => t.HasCheckConstraint("CK_Birikim_HedefTutar", "[HedefTutar] > 0"));

        var islem = model.Entity<GelirGiderIslemi>();
        islem.Property(i => i.Tutar).HasPrecision(18, 2);
        islem.HasOne(i => i.FinansHesabi).WithMany().HasForeignKey(i => i.FinansHesabiId)
            .OnDelete(DeleteBehavior.Restrict);
        islem.HasOne(i => i.Kategori).WithMany().HasForeignKey(i => i.GelirGiderKategoriId)
            .OnDelete(DeleteBehavior.Restrict);
        islem.HasIndex(i => new { i.FinansHesabiId, i.Tarih });
        islem.HasIndex(i => i.Tarih);
        islem.ToTable(t => t.HasCheckConstraint("CK_Islem_Tutar", "[Tutar] > 0"));

        // Aynı tabloya iki farklı bağlantıyı kaynak ve hedef olarak ayırırız.
        var transfer = model.Entity<HesapTransferi>();
        transfer.Property(x => x.Tutar).HasPrecision(18, 2);
        transfer.HasOne(x => x.KaynakHesap).WithMany().HasForeignKey(x => x.KaynakHesapId)
            .OnDelete(DeleteBehavior.Restrict);
        transfer.HasOne(x => x.HedefHesap).WithMany().HasForeignKey(x => x.HedefHesapId)
            .OnDelete(DeleteBehavior.Restrict);
        transfer.HasIndex(x => x.Tarih);
        transfer.ToTable(t => t.HasCheckConstraint("CK_Transfer_TutarHesap",
            "[Tutar] > 0 AND [KaynakHesapId] <> [HedefHesapId]"));
    }
}
