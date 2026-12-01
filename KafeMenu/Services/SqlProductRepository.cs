using KafeMenu.Data;
using KafeMenu.Models;
using Microsoft.EntityFrameworkCore;

namespace KafeMenu.Services;

/// <summary>
/// Ürün verilerini SQL Server (Entity Framework Core) üzerinde yöneten Repository uygulaması.
/// </summary>
public sealed class SqlProductRepository : IProductRepository
{
    private readonly AppDbContext _dbContext;

    public SqlProductRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Products
            .AsNoTracking()
            .OrderByDescending(p => p.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<Product> AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        product.CreatedAtUtc = DateTime.UtcNow;
        await _dbContext.Products.AddAsync(product, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return product;
    }

    public async Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.Products.FindAsync([product.Id], cancellationToken);
        if (existing is null)
        {
            return false;
        }

        existing.Name = product.Name;
        existing.Category = product.Category;
        existing.Price = product.Price;
        existing.Description = product.Description;
        existing.ImageUrl = product.ImageUrl;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<Product?> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.Products.FindAsync([id], cancellationToken);
        if (existing is null)
        {
            return null;
        }

        _dbContext.Products.Remove(existing);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return existing;
    }
}
