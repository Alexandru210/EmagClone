using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{    
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        // Primary Key
        builder.HasKey(c => c.Id);
        
        // Properties
        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnType("nvarchar(100)");
            
        builder.Property(c => c.Description)
            .HasMaxLength(500)
            .HasColumnType("nvarchar(500)");
            
        builder.Property(c => c.Slug)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnType("varchar(100)");
            
        builder.Property(c => c.ImageUrl)
            .HasMaxLength(2000)
            .HasColumnType("nvarchar(2000)");
            
        builder.Property(c => c.Level)
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(c => c.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(c => c.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.HasIndex(c => c.Slug).IsUnique();
        
        // Self-referencing relationship for parent-child categories
        builder.HasOne(c => c.ParentCategory)
            .WithMany(c => c.Subcategories)
            .HasForeignKey(c => c.ParentCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
