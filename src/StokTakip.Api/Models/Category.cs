namespace StokTakip.Api.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // Bir kategorinin birden çok ürünü olur (1-N ilişki)
    public List<Product> Products { get; set; } = new();
}
