using Microsoft.EntityFrameworkCore;
using OgrenciYasamAsistani.Api.Data;
using OgrenciYasamAsistani.Api.Models;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection ayarı bulunamadı.");
ApiBaslangici.Olustur(builder, connectionString).Run();

// Testler de aynı servisler ve aynı yetkilendirme sırasıyla çalışır.
internal static class ApiBaslangici
{
    internal static WebApplication Olustur(WebApplicationBuilder builder, string connectionString)
    {
        builder.Services.AddControllers();
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        builder.Services.AddIdentityApiEndpoints<Kullanici>(options =>
        {
            options.User.RequireUniqueEmail = true;
            options.Password.RequiredLength = 10;
            options.Stores.MaxLengthForKeys = 128;
        }).AddEntityFrameworkStores<AppDbContext>();
        builder.Services.AddAuthorization();
        builder.Services.AddOpenApi();

        var app = builder.Build();
        if (app.Environment.IsDevelopment()) app.MapOpenApi();
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        return app;
    }
}
