using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokTakip.Api.Data;
using StokTakip.Api.Dtos;
using StokTakip.Api.Models;
using StokTakip.Api.Services;

namespace StokTakip.Api.Controllers;

// Kategori işlemleri basit olduğu için ayrı servis yazmadan DbContext ile yapıldı
[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CategoriesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetAll()
        => await _db.Categories
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto(c.Id, c.Name, c.Products.Count))
            .ToListAsync();

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create(CreateCategoryRequest request)
    {
        var name = request.Name.Trim();
        if (await _db.Categories.AnyAsync(c => c.Name == name))
            throw new BusinessRuleException($"'{name}' kategorisi zaten var.");

        var category = new Category { Name = name };
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();

        return Created($"/api/categories/{category.Id}", new CategoryDto(category.Id, category.Name, 0));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _db.Categories.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id)
            ?? throw new NotFoundException($"{id} numaralı kategori bulunamadı.");

        if (category.Products.Count > 0)
            throw new BusinessRuleException("İçinde ürün olan kategori silinemez.");

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
