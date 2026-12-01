using KafeMenu.Models;
using Microsoft.EntityFrameworkCore;

namespace KafeMenu.Data;

/// <summary>
/// Veritabanı ilk oluşturulduğunda tablo boşsa örnek başlangıç ürünlerini ekler.
/// </summary>
public static class DbInitializer
{
    public static async Task SeedIfEmptyAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await dbContext.Database.MigrateAsync();

        if (await dbContext.Products.AnyAsync())
        {
            return;
        }

        var seedProducts = new List<Product>
        {
            new()
            {
                Name = "Trüf Soslu Dana Bonfile",
                Category = "Ana Yemek",
                Price = 485.00m,
                Description = "Dinlendirilmiş ızgara dana bonfile, kremalı trüf mantar sosu, fırınlanmış baby patates ve taze biberiye eşliğinde.",
                ImageUrl = "https://images.unsplash.com/photo-1600891964092-4316c288032e?auto=format&fit=crop&w=900&q=80",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-4)
            },
            new()
            {
                Name = "Karamelli Artisan Latte",
                Category = "İçecek",
                Price = 145.00m,
                Description = "Orta kavrum Etiyopya çekirdeklerinden çift shot espresso, kadifemsi süt köpüğü ve ev yapımı tuzlu karamel sosu.",
                ImageUrl = "https://images.unsplash.com/photo-1509042239860-f550ce710b93?auto=format&fit=crop&w=900&q=80",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-3)
            },
            new()
            {
                Name = "San Sebastian Cheesecake",
                Category = "Tatlı",
                Price = 210.00m,
                Description = "İçi akışkan, üstü hafif karamelize İspanyol usulü fırın cheesecake; yanında sıcak Belçika sütlü çikolata sosu ile.",
                ImageUrl = "https://images.unsplash.com/photo-1533134242443-d4fd215305ad?auto=format&fit=crop&w=900&q=80",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-2)
            },
            new()
            {
                Name = "Burrata & Bruschetta",
                Category = "Başlangıç",
                Price = 240.00m,
                Description = "Ekşi maya kızarmış ekmek üzerinde taze burrata, fırınlanmış çeri domates, fesleğen pesto ve yıllanmış balzamik glaze.",
                ImageUrl = "https://images.unsplash.com/photo-1572695157366-5e585ab2b69f?auto=format&fit=crop&w=900&q=80",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-1)
            }
        };

        await dbContext.Products.AddRangeAsync(seedProducts);
        await dbContext.SaveChangesAsync();
    }
}
