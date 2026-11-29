
using Microsoft.EntityFrameworkCore;    // SQL Server ayarını kullanabilmek için.
using OgrenciYasamAsistani.Api.Data;    // Yazdığımız AppDbContext sınıfına erişmek için.


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// JSON dosyasındaki DefaultConnection değerini okur.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection ayarı bulunamadı.");

// API, AppDbContext oluştururken bu SQL Server bağlantısını kullanır.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
