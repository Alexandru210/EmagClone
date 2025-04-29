using System;

namespace Domain.Entities;

public class OrderItem
{
    public int Id { get; set; }                     // Primary key
    public int OrderId { get; set; }                // Foreign key to order
    public Order Order { get; set; }                // Navigation property to order
    public int ProductId { get; set; }              // Foreign key to product
    public Product Product { get; set; }            // Navigation property to product
    public int Quantity { get; set; }               // Number of items ordered
    public decimal UnitPrice { get; set; }          // Price per unit at time of order
    public decimal Subtotal { get; set; }           // Quantity * UnitPrice
    public decimal DiscountAmount { get; set; }     // Total discount applied
    public decimal FinalPrice { get; set; }         // Subtotal - DiscountAmount
    public string? Notes { get; set; }              // Any special notes for this item
    public DateTime CreatedAt { get; set; }         // When the item was added to order
}
