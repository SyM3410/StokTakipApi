using System.ComponentModel.DataAnnotations;

namespace StokTakip.Api.Dtos;

// DTO: API'nin dışarıya verdiği/aldığı veri. Entity'leri doğrudan dışarı açmıyoruz.

public record CategoryDto(int Id, string Name, int ProductCount);

public record CreateCategoryRequest(
    [Required, StringLength(100, MinimumLength = 2)] string Name);

public record ProductDto(
    int Id,
    string Name,
    string Sku,
    decimal Price,
    int StockQuantity,
    int CriticalLevel,
    bool IsCritical,
    int CategoryId,
    string CategoryName);

public record CreateProductRequest(
    [Required, StringLength(150, MinimumLength = 2)] string Name,
    [Required, StringLength(50, MinimumLength = 2)] string Sku,
    [Range(0.01, 1_000_000)] decimal Price,
    [Range(0, 1_000_000)] int StockQuantity,
    [Range(0, 1_000_000)] int CriticalLevel,
    [Range(1, int.MaxValue)] int CategoryId);

public record UpdateProductRequest(
    [Required, StringLength(150, MinimumLength = 2)] string Name,
    [Range(0.01, 1_000_000)] decimal Price,
    [Range(0, 1_000_000)] int CriticalLevel,
    [Range(1, int.MaxValue)] int CategoryId);

public record StockChangeRequest(
    [Range(1, 100_000)] int Quantity,
    [StringLength(200)] string? Note);

public record StockMovementDto(int Id, string Type, int Quantity, string? Note, DateTime CreatedAt);
