using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using R505_TD1_v2.Models;

namespace R505_TD1_v2.Models.EntityFramework;

public partial class ProductsdbContext : DbContext
{
    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<Brand> Brands { get; set; } = null!;
    public DbSet<TypeProduct> TypeProducts { get; set; } = null!;
    public ProductsdbContext()
    {
    }

    public ProductsdbContext(DbContextOptions<ProductsdbContext> options)
        : base(options)
    {
    }
    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("alexis_qualite_dev");
        modelBuilder.Entity<Product>(e =>
        {
            e.HasKey(p => p.IdProduct);
            
            e.Property(p => p.IdProduct)
                .ValueGeneratedOnAdd();
            
            e.HasOne(p => p.BrandNavigation)
                .WithMany(m => m.Products)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Products_Brand");
            
            e.HasOne(p => p.TypeProductNavigation)
                .WithMany(m => m.Products)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Products_TypeProduct");
        });
        modelBuilder.Entity<TypeProduct>(e =>
        {
            e.HasKey(p => p.IdTypeProduct);
            
            e.Property(p => p.IdTypeProduct)
                .ValueGeneratedOnAdd();

            e.HasMany(p => p.Products)
                .WithOne(m => m.TypeProductNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Brand>(e =>
        {
            e.HasKey(p => p.IdBrand);
            
            e.Property(p => p.IdBrand)
                .ValueGeneratedOnAdd();

            e.HasMany(p => p.Products)
                .WithOne(m => m.BrandNavigation)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });
        
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

public DbSet<R505_TD1_v2.Models.Brand> Brand { get; set; } = default!;
}
