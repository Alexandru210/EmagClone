using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Primary Key
        builder.HasKey(u => u.UserId);
        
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
    }
}
