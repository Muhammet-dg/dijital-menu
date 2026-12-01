using KafeMenu.Models;

namespace KafeMenu.Services;

/// <summary>
/// Ürün veri erişim işlemlerini soyutlayan Repository arayüzü.
/// </summary>
public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Product> AddAsync(Product product, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(Product product, CancellationToken cancellationToken = default);

    Task<Product?> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

