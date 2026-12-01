using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace KafeMenu.Models;

/// <summary>
/// Yeni ürün ekleme ve mevcut ürünü düzenleme formları için doğrulamalı ViewModel.
/// </summary>
public sealed class ProductFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ürün adı zorunludur.")]
    [StringLength(120, ErrorMessage = "Ürün adı en fazla 120 karakter olabilir.")]
    [Display(Name = "Ürün Adı")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Lütfen bir kategori seçiniz.")]
    [Display(Name = "Kategori")]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "Fiyat alanı zorunludur.")]
    [Range(0.01, 100000, ErrorMessage = "Fiyat 0'dan büyük geçerli bir tutar olmalıdır.")]
    [Display(Name = "Fiyat (₺)")]
    public decimal? Price { get; set; }

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    /// <summary>
    /// Formdan yüklenen yeni fotoğraf dosyası (isteğe bağlı).
    /// </summary>
    public IFormFile? Photo { get; set; }

    /// <summary>
    /// Düzenleme ekranında ürünün mevcut fotoğraf yolunu korur.
    /// </summary>
    public string? ExistingImageUrl { get; set; }

    public static IReadOnlyList<string> AllowedCategories { get; } =
    [
        "Başlangıç",
        "Ana Yemek",
        "İçecek",
        "Tatlı"
    ];
}

