using Microsoft.AspNetCore.Http;

namespace KafeMenu.Services;

/// <summary>
/// Ürün fotoğraflarını doğrulama, kaydetme ve silme işlemlerini soyutlayan servis sözleşmesi.
/// </summary>
public interface IImageStorageService
{
    Task<(bool IsSuccess, string? ImageUrl, string? ErrorMessage)> SaveProductImageAsync(
        IFormFile file,
        CancellationToken cancellationToken = default);

    void DeleteLocalImageIfExists(string? imageUrl);

    string GetDefaultImageForCategory(string category);
}

