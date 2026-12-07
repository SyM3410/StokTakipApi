using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using StokTakip.Api.Data;
using StokTakip.Api.Dtos;
using StokTakip.Api.Models;
using StokTakip.Api.Services;

namespace StokTakip.Tests;

// Her test, bellekte açılan geçici bir SQLite veritabanıyla çalışır
public class ProductServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _db;
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new AppDbContext(options);
        _db.Database.EnsureCreated();

        var category = new Category { Name = "Kozmetik" };
        _db.Categories.Add(category);
        _db.Products.Add(new Product { Name = "Krem", Sku = "KOZ-001", Price = 100, StockQuantity = 5, CriticalLevel = 2, Category = category });
        _db.Products.Add(new Product { Name = "Ruj", Sku = "KOZ-002", Price = 80, StockQuantity = 1, CriticalLevel = 3, Category = category });
        _db.SaveChanges();

        _service = new ProductService(_db);
    }

    [Fact]
    public async Task RemoveStock_MoreThanAvailable_ThrowsAndKeepsStock()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(
            () => _service.RemoveStockAsync(1, new StockChangeRequest(10, null)));

        var product = await _service.GetByIdAsync(1);
        Assert.Equal(5, product.StockQuantity);
    }

    [Fact]
    public async Task AddStock_IncreasesQuantity_AndRecordsMovement()
    {
        var result = await _service.AddStockAsync(1, new StockChangeRequest(10, "Tedarik"));

        Assert.Equal(15, result.StockQuantity);
        var movements = await _service.GetMovementsAsync(1);
        Assert.Single(movements);
        Assert.Equal("Giriş", movements[0].Type);
    }

    [Fact]
    public async Task RemoveStock_ValidAmount_DecreasesQuantity()
    {
        var result = await _service.RemoveStockAsync(1, new StockChangeRequest(4, "Sipariş"));

        Assert.Equal(1, result.StockQuantity);
        Assert.True(result.IsCritical);
    }

    [Fact]
    public async Task Create_DuplicateSku_Throws()
    {
        var request = new CreateProductRequest("Başka Krem", "koz-001", 50, 0, 1, 1);

        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.CreateAsync(request));
    }

    [Fact]
    public async Task Create_UnknownCategory_ThrowsNotFound()
    {
        var request = new CreateProductRequest("Tişört", "TEK-001", 50, 0, 1, 99);

        await Assert.ThrowsAsync<NotFoundException>(() => _service.CreateAsync(request));
    }

    [Fact]
    public async Task GetCritical_ReturnsOnlyCriticalProducts()
    {
        var critical = await _service.GetCriticalAsync();

        Assert.Single(critical);
        Assert.Equal("KOZ-002", critical[0].Sku);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }
}
