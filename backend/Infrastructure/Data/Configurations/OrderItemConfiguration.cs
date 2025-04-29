using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        // Primary Key
        builder.HasKey(oi => oi.Id);
        
        // Properties
        builder.Property(oi => oi.Quantity)
            .IsRequired()
            .HasDefaultValue(1);
            
        builder.Property(oi => oi.UnitPrice)
            .HasColumnType("decimal(18,2)")
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(oi => oi.Subtotal)
            .HasColumnType("decimal(18,2)")
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(oi => oi.DiscountAmount)
            .HasColumnType("decimal(18,2)")
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(oi => oi.FinalPrice)
            .HasColumnType("decimal(18,2)")
            .IsRequired()
            .HasDefaultValue(0);
            
        builder.Property(oi => oi.Notes)
            .HasMaxLength(500)
            .HasColumnType("nvarchar(500)");
            
        builder.Property(oi => oi.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        // Indexes
        builder.HasIndex(oi => oi.OrderId);
        builder.HasIndex(oi => oi.ProductId);

        // Relationships
        builder.HasOne(oi => oi.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(oi => oi.Product)
            .WithMany()
            .HasForeignKey(oi => oi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
