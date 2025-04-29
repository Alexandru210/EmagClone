using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class ProductReviewConfiguration : IEntityTypeConfiguration<ProductReview>
{
    public void Configure(EntityTypeBuilder<ProductReview> builder)
    {
        // Primary Key
        builder.HasKey(pr => pr.Id);
        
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
            
        builder.Property(pr => pr.IsVerifiedPurchase)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(pr => pr.LikesCount)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(pr => pr.IsApproved)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(pr => pr.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(pr => pr.UpdatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        // Indexes
        builder.HasIndex(pr => new { pr.ProductId, pr.IsApproved });
        builder.HasIndex(pr => new { pr.UserId, pr.CreatedAt });
        builder.HasIndex(pr => pr.Rating);

        // Relationships
        builder.HasOne(pr => pr.Product)
            .WithMany(p => p.Reviews)
            .HasForeignKey(pr => pr.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(pr => pr.User)
            .WithMany(u => u.Reviews)
            .HasForeignKey(pr => pr.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
