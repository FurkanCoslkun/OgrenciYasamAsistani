using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OgrenciYasamAsistani.Api.Data;

try
{
    HesapTestleri.Calistir();
    await using (var test = Sunucu("Server=.;Database=OyaModelTest")) ModelTestleri.Calistir(test.Services);
    if (args is ["--yerel"]) return 0;
    await SqlTesti();
    return 0;
}
catch (Exception hata)
{
    Console.Error.WriteLine($"TEST BAŞARISIZ: {hata}");
    return 1;
}

static async Task SqlTesti()
{
    // Sunucu adresi sabittir. Uygulamanın bağlantı dizesini okumayız.
    string ad = $"OyaTest_{Guid.NewGuid():N}";
    var ayar = new SqlConnectionStringBuilder
    {
        DataSource = @".\SQLEXPRESS", InitialCatalog = "master", IntegratedSecurity = true,
        TrustServerCertificate = true, Pooling = false, ConnectTimeout = 5
    };
    await using var master = new SqlConnection(ayar.ConnectionString);
    await master.OpenAsync();
    await using var olustur = new SqlCommand($"CREATE DATABASE [{ad}]", master);
    await olustur.ExecuteNonQueryAsync();
    Console.WriteLine($"Geçici test veritabanı oluşturuldu: {ad}");
    try
    {
        ayar.InitialCatalog = ad;
        await using var app = Sunucu(ayar.ConnectionString);
        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Database.MigrateAsync();
        }
        await app.StartAsync();
        await Senaryolar.Calistir(new Uri(app.Urls.Single() + "/api/"));
        await app.StopAsync();
    }
    finally
    {
        // Yalnızca yukarıda oluşturma işlemi başarılı olmuş rastgele isim kullanılır.
        await using var kaldir = new SqlCommand($"DROP DATABASE [{ad}]", master);
        await kaldir.ExecuteNonQueryAsync();
        Console.WriteLine("Geçici test veritabanı kaldırıldı.");
    }
}

static WebApplication Sunucu(string baglanti)
{
    var builder = WebApplication.CreateBuilder(new WebApplicationOptions
    {
        ApplicationName = typeof(AppDbContext).Assembly.GetName().Name,
        EnvironmentName = "Test"
    });
    builder.Logging.ClearProviders();
    builder.Logging.AddConsole().SetMinimumLevel(LogLevel.Error);
    builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
    builder.WebHost.UseUrls("http://127.0.0.1:0");
    return ApiBaslangici.Olustur(builder, baglanti);
}
