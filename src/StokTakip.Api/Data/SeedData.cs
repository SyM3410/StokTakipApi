using StokTakip.Api.Models;

namespace StokTakip.Api.Data;

// Uygulama ilk açıldığında veritabanı boşsa örnek veri ekler
public static class SeedData
{
    public static void Initialize(AppDbContext db)
    {
        if (db.Categories.Any()) return;

        var kozmetik = new Category { Name = "Kozmetik" };
        var tekstil = new Category { Name = "Tekstil" };

        db.Categories.AddRange(kozmetik, tekstil);
        db.Products.AddRange(
            new Product { Name = "Nemlendirici Krem 50 ml", Sku = "KOZ-001", Price = 249.90m, StockQuantity = 40, CriticalLevel = 10, Category = kozmetik },
            new Product { Name = "Güneş Kremi SPF50", Sku = "KOZ-002", Price = 389.00m, StockQuantity = 6, CriticalLevel = 10, Category = kozmetik },
            new Product { Name = "Pamuklu Tişört (M)", Sku = "TEK-001", Price = 199.00m, StockQuantity = 120, CriticalLevel = 20, Category = tekstil },
            new Product { Name = "Kot Pantolon (32)", Sku = "TEK-002", Price = 749.00m, StockQuantity = 15, CriticalLevel = 15, Category = tekstil }
        );
        db.SaveChanges();
    }
}
