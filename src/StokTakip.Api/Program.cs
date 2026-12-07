using Microsoft.EntityFrameworkCore;
using StokTakip.Api.Data;
using StokTakip.Api.Infrastructure;
using StokTakip.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Veritabanı: SQLite (bağlantı cümlesi appsettings.json'da)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// Dependency Injection: her istek için bir ProductService örneği
builder.Services.AddScoped<IProductService, ProductService>();

// Hata yönetimi: servis hatalarını anlamlı HTTP cevaplarına çevirir
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();

var app = builder.Build();

app.UseExceptionHandler();

// Veritabanını oluştur ve boşsa örnek veri ekle
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    SeedData.Initialize(db);
}

// Swagger arayüzü: tarayıcıdan API'yi deneyebilmek için (/swagger)
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
