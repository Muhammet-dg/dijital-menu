using KafeMenu.Models;
using Microsoft.EntityFrameworkCore;

namespace KafeMenu.Data;

/// <summary>
/// Uygulamanın SQL Server veritabanı bağlantısını ve tablolarını yöneten EF Core DbContext sınıfı.
/// </summary>
public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(120);

            entity.Property(p => p.Category)
                .IsRequired()
                .HasMaxLength(60);

            entity.Property(p => p.Price)
                .HasPrecision(18, 2);

            entity.Property(p => p.Description)
                .HasMaxLength(500);

            entity.Property(p => p.ImageUrl)
                .IsRequired()
                .HasMaxLength(500);
        });
    }
}
