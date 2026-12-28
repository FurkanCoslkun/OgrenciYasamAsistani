
using Microsoft.EntityFrameworkCore;    // SQL Server ayarını kullanabilmek için.
using OgrenciYasamAsistani.Api.Data;    // Yazdığımız AppDbContext sınıfına erişmek için.
using OgrenciYasamAsistani.Api.Models;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor(); // EF sorguları, isteği yapan öğrenciyi oturumdan öğrenir.

// JSON dosyasındaki DefaultConnection değerini okur.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection ayarı bulunamadı.");

// API, AppDbContext oluştururken bu SQL Server bağlantısını kullanır.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Identity, kullanıcı bilgilerini mevcut SQL Server veritabanında tutacak.
builder.Services.AddIdentityApiEndpoints<Kullanici>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 10;
    options.Stores.MaxLengthForKeys = 128;
}).AddEntityFrameworkStores<AppDbContext>();
builder.Services.AddAuthorization();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication(); // İstekle gelen kimlik bilgisini kontrol eder.
app.UseAuthorization();  // İstenen işlem için erişim kurallarını uygular.

app.MapControllers();

app.Run();
