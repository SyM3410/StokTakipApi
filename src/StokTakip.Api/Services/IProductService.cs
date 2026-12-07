using StokTakip.Api.Dtos;

namespace StokTakip.Api.Services;

public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync(int? categoryId, string? search);
    Task<ProductDto> GetByIdAsync(int id);
    Task<ProductDto> CreateAsync(CreateProductRequest request);
    Task<ProductDto> UpdateAsync(int id, UpdateProductRequest request);
    Task DeleteAsync(int id);

    Task<ProductDto> AddStockAsync(int id, StockChangeRequest request);
    Task<ProductDto> RemoveStockAsync(int id, StockChangeRequest request);
    Task<List<ProductDto>> GetCriticalAsync();
    Task<List<StockMovementDto>> GetMovementsAsync(int id);
}
