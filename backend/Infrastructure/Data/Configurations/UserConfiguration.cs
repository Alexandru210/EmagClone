using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Primary Key
        builder.HasKey(u => u.Id);
        
        // Properties
        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(255)
            .HasColumnType("varchar(255)");
            
        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(1000)
            .HasColumnType("nvarchar(1000)");
            
        builder.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnType("nvarchar(100)");
            
        builder.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnType("nvarchar(100)");
            
        builder.Property(u => u.PhoneNumber)
            .HasMaxLength(20)
            .HasColumnType("varchar(20)");
            
        builder.Property(u => u.EmailConfirmed)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(u => u.PhoneConfirmed)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(u => u.TwoFactorEnabled)
            .IsRequired()
            .HasDefaultValue(false);
            
        builder.Property(u => u.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");
            
        builder.Property(u => u.LastLogin);
            
        builder.Property(u => u.IsActive)
            .IsRequired()
            .HasDefaultValue(true);
            
        builder.Property(u => u.Avatar)
            .HasMaxLength(2000)
            .HasColumnType("nvarchar(2000)");

        // Indexes
        builder.HasIndex(u => u.Email).IsUnique();
        builder.HasIndex(u => u.PhoneNumber).IsUnique();
        builder.HasIndex(u => u.CreatedAt);
        builder.HasIndex(u => u.IsActive);

        // Relationships
        builder.HasMany(u => u.Addresses)
            .WithOne(a => a.User)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(u => u.Orders)
            .WithOne(o => o.User)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(u => u.Reviews)
            .WithOne(r => r.User)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Many-to-Many relationship with Products (WishList)
        builder.HasMany(u => u.WishList)
            .WithMany()
            .UsingEntity(j => j.ToTable("UserWishList"));
    }
}
