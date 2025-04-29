using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        // Primary Key
        builder.HasKey(p => p.Id);

        // Properties
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200)
            .HasColumnType("nvarchar(200)");
            
        builder.Property(p => p.Description)
            .IsRequired()
            .HasColumnType("nvarchar(max)");
            
        builder.Property(p => p.Slug)
            .IsRequired()
            .HasMaxLength(200)
            .HasColumnType("varchar(200)");
            
        builder.Property(p => p.SKU)
            .IsRequired()
            .HasMaxLength(50)
            .HasColumnType("varchar(50)");
            
        builder.Property(p => p.Price)
            .HasColumnType("decimal(18,2)")
            .IsRequired()
            .HasDefaultValue(0);
              builder.Property(p => p.DiscountedPrice)
            .HasColumnType("decimal(18,2)");
            
        builder.Property(p => p.Stock)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(p => p.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(p => p.UpdatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        // Indexes
        builder.HasIndex(p => p.Slug).IsUnique();
        builder.HasIndex(p => p.SKU).IsUnique();
        builder.HasIndex(p => new { p.CategoryId, p.IsActive });

        // Relationships
        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Images)
            .WithOne(i => i.Product)
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Specifications)
            .WithOne(s => s.Product)
            .HasForeignKey(s => s.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Reviews)
            .WithOne(r => r.Product)
            .HasForeignKey(r => r.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
