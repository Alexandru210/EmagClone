using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        // Primary Key
        builder.HasKey(p => p.ProductId);

        // Properties
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200)
            .HasColumnType("nvarchar(200)");

        builder.Property(p => p.Description)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.Property(p => p.Price)
            .HasColumnType("decimal(18,2)")
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(p => p.Stock)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(p => p.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(p => p.UpdatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(p => p.Rating)
            .IsRequired()
            .HasDefaultValue(0.00);

        builder.Property(p => p.ReviewCount)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(p => p.IsFeatured)
            .IsRequired()
            .HasDefaultValue(0);

        // Indexes
        builder.HasIndex(p => new { p.CategoryId, p.IsActive });
    }
}
