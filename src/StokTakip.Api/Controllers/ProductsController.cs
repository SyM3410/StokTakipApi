using Microsoft.AspNetCore.Mvc;
using StokTakip.Api.Dtos;
using StokTakip.Api.Services;

namespace StokTakip.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }

    // GET api/products?categoryId=1&search=krem
    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetAll([FromQuery] int? categoryId, [FromQuery] string? search)
        => await _service.GetAllAsync(categoryId, search);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
        => await _service.GetByIdAsync(id);

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(CreateProductRequest request)
    {
        var created = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProductDto>> Update(int id, UpdateProductRequest request)
        => await _service.UpdateAsync(id, request);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }

    // POST api/products/1/stock-in   { "quantity": 10, "note": "Tedarikçiden geldi" }
    [HttpPost("{id:int}/stock-in")]
    public async Task<ActionResult<ProductDto>> StockIn(int id, StockChangeRequest request)
        => await _service.AddStockAsync(id, request);

    // POST api/products/1/stock-out  { "quantity": 3, "note": "Sipariş #123" }
    [HttpPost("{id:int}/stock-out")]
    public async Task<ActionResult<ProductDto>> StockOut(int id, StockChangeRequest request)
        => await _service.RemoveStockAsync(id, request);

    // Stoğu kritik seviyede veya altında olan ürünler
    [HttpGet("critical")]
    public async Task<ActionResult<List<ProductDto>>> GetCritical()
        => await _service.GetCriticalAsync();

    [HttpGet("{id:int}/movements")]
    public async Task<ActionResult<List<StockMovementDto>>> GetMovements(int id)
        => await _service.GetMovementsAsync(id);
}
