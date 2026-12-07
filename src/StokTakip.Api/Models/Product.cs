namespace StokTakip.Api.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Stok kodu, her ürün için benzersiz (veritabanında unique index var)
    public string Sku { get; set; } = string.Empty;

    public decimal Price { get; set; }
    public int StockQuantity { get; set; }

    // Stok bu sayıya veya altına düşerse ürün "kritik" sayılır
    public int CriticalLevel { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public List<StockMovement> Movements { get; set; } = new();

    public bool IsCritical => StockQuantity <= CriticalLevel;
}
