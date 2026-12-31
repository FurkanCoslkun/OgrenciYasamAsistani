using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using OgrenciYasamAsistani.Api.Data;

internal static class ModelTestleri
{
    // Sorguları SQL'e çevirir, bağlantı açmaz. Canlı iki hesap testi Senaryolar'dadır.
    public static void Calistir(IServiceProvider servisler)
    {
        // Yeni bir ekran için eklenen API işlemi yanlışlıkla herkese açık kalmasın.
        var islemler = servisler.GetRequiredService<IActionDescriptorCollectionProvider>()
            .ActionDescriptors.Items.OfType<ControllerActionDescriptor>();
        var acik = islemler.Where(i => !i.EndpointMetadata.OfType<IAuthorizeData>().Any()
                || i.EndpointMetadata.OfType<IAllowAnonymous>().Any())
            .Select(i => $"{i.ControllerName}.{i.ActionName}").Order().ToArray();
        if (!acik.SequenceEqual(["Kullanici.Giris", "Kullanici.Kayit"]))
            throw new Exception("Oturum gerektirmeyen API işlemleri: " + string.Join(", ", acik));
        Console.WriteLine("Geçti: yalnızca giriş ve kayıt işlemleri oturumsuz erişime açık.");

        var oturum = servisler.GetRequiredService<IHttpContextAccessor>();
        try
        {
            foreach (var id in new[] { "78441", "78442" })
            {
                oturum.HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, id)], "Test"))
                };
                using var kapsam = servisler.CreateScope();
                var db = kapsam.ServiceProvider.GetRequiredService<AppDbContext>();
                IQueryable[] tablolar = [db.Donemler, db.Dersler, db.DersKaynaklari, db.DersProgramlari,
                    db.DevamsizlikKayitlari, db.CalismaKayitlari, db.CalismaHedefleri, db.Gorevler,
                    db.GorevTarihleri, db.FinansHesaplari, db.GelirGiderKategorileri, db.GelirGiderIslemleri,
                    db.HesapTransferleri, db.Butceler, db.BirikimHedefleri];
                foreach (var tablo in tablolar)
                {
                    var sql = tablo.ToQueryString();
                    if (!sql.Contains(id) || !sql.Contains("WHERE") || !sql.Contains("KullaniciId"))
                        throw new Exception($"Kullanıcı filtresi eksik: {tablo.ElementType.Name}");
                }
                if (db.Database.HasPendingModelChanges()) throw new Exception("Model ile son migration uyuşmuyor.");
                if (db.GetService<IMigrator>().GenerateScript().Length == 0)
                    throw new Exception("Kurulum SQL'i üretilemedi.");
            }
            Console.WriteLine("Geçti: 15 sorgunun iki kullanıcı için SQL üretimi ve migration uyumu.");
        }
        finally { oturum.HttpContext = null; }
    }
}
