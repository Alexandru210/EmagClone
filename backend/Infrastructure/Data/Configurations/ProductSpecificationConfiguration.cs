using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class ProductSpecificationConfiguration : IEntityTypeConfiguration<ProductSpecification>
{
    public void Configure(EntityTypeBuilder<ProductSpecification> builder)
    {
        // Primary Key
        builder.HasKey(ps => ps.Id);
        
        // Properties
        builder.Property(ps => ps.Key)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnType("nvarchar(100)");
            
        builder.Property(ps => ps.Value)
            .IsRequired()
            .HasMaxLength(500)
            .HasColumnType("nvarchar(500)");
            
        builder.Property(ps => ps.Group)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnType("nvarchar(100)");
            
        builder.Property(ps => ps.DisplayOrder)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(ps => ps.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(ps => ps.UpdatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        // Indexes
        builder.HasIndex(ps => new { ps.ProductId, ps.Group, ps.DisplayOrder });
        builder.HasIndex(ps => new { ps.Key, ps.Value });

        // Relationship with Product
        builder.HasOne(ps => ps.Product)
            .WithMany(p => p.Specifications)
            .HasForeignKey(ps => ps.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
