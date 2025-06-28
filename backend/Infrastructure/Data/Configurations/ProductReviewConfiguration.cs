using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class ProductReviewConfiguration : IEntityTypeConfiguration<ProductReview>
{
    public void Configure(EntityTypeBuilder<ProductReview> builder)
    {
        // Primary Key
        builder.HasKey(pr => pr.ReviewId);
        
        // Properties
        builder.Property(pr => pr.Title)
            .IsRequired()
            .HasMaxLength(200)
            .HasColumnType("nvarchar(200)");
            
        builder.Property(pr => pr.Content)
            .IsRequired()
            .HasMaxLength(2000)
            .HasColumnType("nvarchar(2000)");
            
        builder.Property(pr => pr.Rating)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(pr => pr.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(pr => pr.UpdatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        // Indexes
        builder.HasIndex(pr => new { pr.UserId, pr.CreatedAt });
        builder.HasIndex(pr => pr.Rating);
    }
}
