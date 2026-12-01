namespace KafeMenu.Models;

/// <summary>
/// Admin ana sayfasındaki istatistik kartları ve ürün tablosu verilerini taşır.
/// </summary>
public sealed class AdminDashboardViewModel
{
    public IReadOnlyList<Product> Products { get; init; } = [];

    public int TotalProducts => Products.Count;

    public int CategoryCount => Products
        .Select(p => p.Category)
        .Where(c => !string.IsNullOrWhiteSpace(c))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .Count();

    public decimal AveragePrice => Products.Count == 0
        ? 0
        : Math.Round(Products.Average(p => p.Price), 0);
}

