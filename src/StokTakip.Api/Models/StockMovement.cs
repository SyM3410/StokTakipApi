namespace StokTakip.Api.Models;

public enum MovementType
{
    In = 1,   // Stok girişi
    Out = 2   // Stok çıkışı
}

// Her stok değişikliği kayıt altına alınır, böylece geçmiş izlenebilir
public class StockMovement
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public MovementType Type { get; set; }
    public int Quantity { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
