using Microsoft.AspNetCore.Http;

namespace KafeMenu.Services;

/// <summary>
/// Ürün görsellerini wwwroot/uploads/products klasörüne kaydeden ve yöneten yerel depolama servisi.
/// </summary>
public sealed class LocalImageStorageService : IImageStorageService
{
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB
    private const string UploadRelativeFolder = "/uploads/products/";

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };

    private readonly IWebHostEnvironment _environment;

    public LocalImageStorageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<(bool IsSuccess, string? ImageUrl, string? ErrorMessage)> SaveProductImageAsync(
        IFormFile file,
        CancellationToken cancellationToken = default)
    {
        if (file.Length == 0)
        {
            return (false, null, "Seçilen fotoğraf dosyası boş.");
        }

        if (file.Length > MaxFileSizeBytes)
        {
            return (false, null, "Fotoğraf boyutu en fazla 5 MB olabilir.");
        }

        var extension = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
        {
            return (false, null, "Yalnızca JPG, JPEG, PNG veya WEBP formatında fotoğraf yükleyebilirsiniz.");
        }

        var uploadDirectory = Path.Combine(_environment.WebRootPath, "uploads", "products");
        Directory.CreateDirectory(uploadDirectory);

        var uniqueFileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var physicalPath = Path.Combine(uploadDirectory, uniqueFileName);

        await using var stream = File.Create(physicalPath);
        await file.CopyToAsync(stream, cancellationToken);

        return (true, $"{UploadRelativeFolder}{uniqueFileName}", null);
    }

    public void DeleteLocalImageIfExists(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl) ||
            !imageUrl.StartsWith(UploadRelativeFolder, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var fileName = Path.GetFileName(imageUrl);
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return;
        }

        var physicalPath = Path.Combine(_environment.WebRootPath, "uploads", "products", fileName);
        if (File.Exists(physicalPath))
        {
            File.Delete(physicalPath);
        }
    }

    public string GetDefaultImageForCategory(string category) => category switch
    {
        "Başlangıç" => "https://images.unsplash.com/photo-1572695157366-5e585ab2b69f?auto=format&fit=crop&w=900&q=80",
        "Ana Yemek" => "https://images.unsplash.com/photo-1600891964092-4316c288032e?auto=format&fit=crop&w=900&q=80",
        "İçecek" => "https://images.unsplash.com/photo-1509042239860-f550ce710b93?auto=format&fit=crop&w=900&q=80",
        "Tatlı" => "https://images.unsplash.com/photo-1533134242443-d4fd215305ad?auto=format&fit=crop&w=900&q=80",
        _ => "https://images.unsplash.com/photo-1504674900247-0877df9cc836?auto=format&fit=crop&w=900&q=80"
    };
}

