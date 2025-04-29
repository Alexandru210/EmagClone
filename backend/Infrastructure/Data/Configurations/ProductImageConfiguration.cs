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
        builder.Property(pi => pi.ImageUrl)
            .IsRequired()
            .HasMaxLength(2000)
            .HasColumnType("nvarchar(2000)");
            
        builder.Property(pi => pi.ThumbnailUrl)
            .IsRequired()
            .HasMaxLength(2000)
            .HasColumnType("nvarchar(2000)");
            
        builder.Property(pi => pi.IsMain)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(pi => pi.DisplayOrder)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(pi => pi.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        // Indexes
        builder.HasIndex(pi => new { pi.ProductId, pi.IsMain });
        builder.HasIndex(pi => new { pi.ProductId, pi.DisplayOrder });

        // Relationship with Product
        builder.HasOne(pi => pi.Product)
            .WithMany(p => p.Images)
            .HasForeignKey(pi => pi.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
