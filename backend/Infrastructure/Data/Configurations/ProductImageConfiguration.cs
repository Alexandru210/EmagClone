using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        // Primary Key
        builder.HasKey(pi => pi.Id);

        // Properties
        builder.Property(pi => pi.FileName)
            .IsRequired()
            .HasMaxLength(2000)
            .HasColumnType("nvarchar(2000)");

        builder.Property(pi => pi.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        // Indexes
        builder.HasIndex(pi => pi.ProductId);
    }
}
