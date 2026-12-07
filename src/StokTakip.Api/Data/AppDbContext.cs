using Microsoft.EntityFrameworkCore;
using StokTakip.Api.Models;

namespace StokTakip.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(e =>
        {
            e.Property(c => c.Name).HasMaxLength(100).IsRequired();
            e.HasIndex(c => c.Name).IsUnique();
        });

        modelBuilder.Entity<Product>(e =>
        {
            e.Property(p => p.Name).HasMaxLength(150).IsRequired();
            e.Property(p => p.Sku).HasMaxLength(50).IsRequired();
            e.HasIndex(p => p.Sku).IsUnique();
            e.Ignore(p => p.IsCritical); // Hesaplanan alan, tabloda tutulmaz

            // Kategoride ürün varken kategori silinemesin
            e.HasOne(p => p.Category)
             .WithMany(c => c.Products)
             .HasForeignKey(p => p.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<StockMovement>(e =>
        {
            e.Property(m => m.Note).HasMaxLength(200);
            e.HasOne(m => m.Product)
             .WithMany(p => p.Movements)
             .HasForeignKey(m => m.ProductId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
