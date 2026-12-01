using KafeMenu.Models;
using KafeMenu.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KafeMenu.Controllers;

/// <summary>
/// Dijital menü yönetim paneli. Yalnızca "Admin" rolüne sahip doğrulanmış kullanıcılar erişebilir.
/// </summary>
[Authorize(Roles = "Admin")]
public sealed class AdminController : Controller
{
    private readonly IProductRepository _productRepository;
    private readonly IImageStorageService _imageStorageService;

    public AdminController(
        IProductRepository productRepository,
        IImageStorageService imageStorageService)
    {
        _productRepository = productRepository;
        _imageStorageService = imageStorageService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetAllAsync(cancellationToken);
        var viewModel = new AdminDashboardViewModel { Products = products };

        return View(viewModel);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new ProductFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model, CancellationToken cancellationToken)
    {
        ValidateCategory(model.Category);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string imageUrl;
        if (model.Photo is not null && model.Photo.Length > 0)
        {
            var uploadResult = await _imageStorageService.SaveProductImageAsync(model.Photo, cancellationToken);
            if (!uploadResult.IsSuccess)
            {
                ModelState.AddModelError(nameof(model.Photo), uploadResult.ErrorMessage ?? "Fotoğraf yüklenemedi.");
                return View(model);
            }

            imageUrl = uploadResult.ImageUrl!;
        }
        else
        {
            imageUrl = _imageStorageService.GetDefaultImageForCategory(model.Category);
        }

        var product = new Product
        {
            Name = model.Name.Trim(),
            Category = model.Category.Trim(),
            Price = model.Price!.Value,
            Description = model.Description?.Trim() ?? string.Empty,
            ImageUrl = imageUrl
        };

        await _productRepository.AddAsync(product, cancellationToken);
        TempData["SuccessMessage"] = $"\"{product.Name}\" menüye başarıyla eklendi.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            TempData["ErrorMessage"] = "Düzenlenmek istenen ürün bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        var model = new ProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Category = product.Category,
            Price = product.Price,
            Description = product.Description,
            ExistingImageUrl = product.ImageUrl
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductFormViewModel model, CancellationToken cancellationToken)
    {
        var existingProduct = await _productRepository.GetByIdAsync(model.Id, cancellationToken);
        if (existingProduct is null)
        {
            TempData["ErrorMessage"] = "Güncellenmek istenen ürün bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        model.ExistingImageUrl = existingProduct.ImageUrl;
        ValidateCategory(model.Category);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var imageUrl = existingProduct.ImageUrl;
        if (model.Photo is not null && model.Photo.Length > 0)
        {
            var uploadResult = await _imageStorageService.SaveProductImageAsync(model.Photo, cancellationToken);
            if (!uploadResult.IsSuccess)
            {
                ModelState.AddModelError(nameof(model.Photo), uploadResult.ErrorMessage ?? "Fotoğraf yüklenemedi.");
                return View(model);
            }

            _imageStorageService.DeleteLocalImageIfExists(existingProduct.ImageUrl);
            imageUrl = uploadResult.ImageUrl!;
        }

        var updatedProduct = new Product
        {
            Id = existingProduct.Id,
            Name = model.Name.Trim(),
            Category = model.Category.Trim(),
            Price = model.Price!.Value,
            Description = model.Description?.Trim() ?? string.Empty,
            ImageUrl = imageUrl
        };

        await _productRepository.UpdateAsync(updatedProduct, cancellationToken);
        TempData["SuccessMessage"] = $"\"{updatedProduct.Name}\" başarıyla güncellendi.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deletedProduct = await _productRepository.DeleteAsync(id, cancellationToken);
        if (deletedProduct is null)
        {
            TempData["ErrorMessage"] = "Silinmek istenen ürün bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        _imageStorageService.DeleteLocalImageIfExists(deletedProduct.ImageUrl);
        TempData["SuccessMessage"] = $"\"{deletedProduct.Name}\" menüden silindi.";

        return RedirectToAction(nameof(Index));
    }

    private void ValidateCategory(string? category)
    {
        if (!string.IsNullOrWhiteSpace(category) &&
            !ProductFormViewModel.AllowedCategories.Contains(category.Trim()))
        {
            ModelState.AddModelError(nameof(ProductFormViewModel.Category), "Geçersiz kategori seçimi.");
        }
    }
}
