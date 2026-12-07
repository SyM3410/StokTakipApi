using Microsoft.EntityFrameworkCore;
using StokTakip.Api.Data;
using StokTakip.Api.Dtos;
using StokTakip.Api.Models;

namespace StokTakip.Api.Services;

// İş kuralları burada; controller sadece isteği alıp buraya iletir
public class ProductService : IProductService
{
    private readonly AppDbContext _db;

    public ProductService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ProductDto>> GetAllAsync(int? categoryId, string? search)
    {
        var query = _db.Products.Include(p => p.Category).AsNoTracking();

        if (categoryId is not null)
            query = query.Where(p => p.CategoryId == categoryId);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search) || p.Sku.Contains(search));

        var products = await query.OrderBy(p => p.Name).ToListAsync();
        return products.Select(ToDto).ToList();
    }

    public async Task<ProductDto> GetByIdAsync(int id)
    {
        return ToDto(await FindProductAsync(id));
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequest request)
    {
        await EnsureCategoryExistsAsync(request.CategoryId);

        var sku = request.Sku.Trim().ToUpperInvariant();
        if (await _db.Products.AnyAsync(p => p.Sku == sku))
            throw new BusinessRuleException($"'{sku}' stok kodu zaten kullanılıyor.");

        var product = new Product
        {
            Name = request.Name.Trim(),
            Sku = sku,
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            CriticalLevel = request.CriticalLevel,
            CategoryId = request.CategoryId
        };

        // Açılış stoğu varsa onu da hareket olarak kaydet
        if (request.StockQuantity > 0)
        {
            product.Movements.Add(new StockMovement
            {
                Type = MovementType.In,
                Quantity = request.StockQuantity,
                Note = "Açılış stoğu"
            });
        }

        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return await GetByIdAsync(product.Id);
    }

    public async Task<ProductDto> UpdateAsync(int id, UpdateProductRequest request)
    {
        var product = await FindProductAsync(id);
        await EnsureCategoryExistsAsync(request.CategoryId);

        // Stok miktarı burada değişmez; sadece giriş/çıkış ile değişir
        product.Name = request.Name.Trim();
        product.Price = request.Price;
        product.CriticalLevel = request.CriticalLevel;
        product.CategoryId = request.CategoryId;

        await _db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var product = await FindProductAsync(id);
        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
    }

    public async Task<ProductDto> AddStockAsync(int id, StockChangeRequest request)
    {
        var product = await FindProductAsync(id);

        product.StockQuantity += request.Quantity;
        product.Movements.Add(new StockMovement
        {
            Type = MovementType.In,
            Quantity = request.Quantity,
            Note = request.Note
        });

        await _db.SaveChangesAsync();
        return ToDto(product);
    }

    public async Task<ProductDto> RemoveStockAsync(int id, StockChangeRequest request)
    {
        var product = await FindProductAsync(id);

        // Temel iş kuralı: stok eksiye düşemez
        if (request.Quantity > product.StockQuantity)
            throw new BusinessRuleException(
                $"Yetersiz stok. Mevcut: {product.StockQuantity}, istenen: {request.Quantity}.");

        product.StockQuantity -= request.Quantity;
        product.Movements.Add(new StockMovement
        {
            Type = MovementType.Out,
            Quantity = request.Quantity,
            Note = request.Note
        });

        await _db.SaveChangesAsync();
        return ToDto(product);
    }

    public async Task<List<ProductDto>> GetCriticalAsync()
    {
        var products = await _db.Products
            .Include(p => p.Category)
            .AsNoTracking()
            .Where(p => p.StockQuantity <= p.CriticalLevel)
            .OrderBy(p => p.StockQuantity)
            .ToListAsync();

        return products.Select(ToDto).ToList();
    }

    public async Task<List<StockMovementDto>> GetMovementsAsync(int id)
    {
        await FindProductAsync(id);

        var movements = await _db.StockMovements
            .AsNoTracking()
            .Where(m => m.ProductId == id)
            .OrderByDescending(m => m.Id)
            .ToListAsync();

        return movements
            .Select(m => new StockMovementDto(
                m.Id,
                m.Type == MovementType.In ? "Giriş" : "Çıkış",
                m.Quantity,
                m.Note,
                m.CreatedAt))
            .ToList();
    }

    private async Task<Product> FindProductAsync(int id)
    {
        return await _db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id)
            ?? throw new NotFoundException($"{id} numaralı ürün bulunamadı.");
    }

    private async Task EnsureCategoryExistsAsync(int categoryId)
    {
        if (!await _db.Categories.AnyAsync(c => c.Id == categoryId))
            throw new NotFoundException($"{categoryId} numaralı kategori bulunamadı.");
    }

    private static ProductDto ToDto(Product p) => new(
        p.Id,
        p.Name,
        p.Sku,
        p.Price,
        p.StockQuantity,
        p.CriticalLevel,
        p.IsCritical,
        p.CategoryId,
        p.Category?.Name ?? string.Empty);
}
