using System;

namespace Domain.Entities;

public class OrderItem
{
    public int Id { get; set; }                     // Primary key
    public int OrderId { get; set; }                // Foreign key to order
    public Order Order { get; set; }                // Navigation property to order
    public int ProductId { get; set; }              // Foreign key to product
    public Product Product { get; set; }            // Navigation property to product
    public string ProductName { get; set; }         // Product name at time of purchase
    public decimal UnitPrice { get; set; }          // Price per unit at time of purchase
    public int Quantity { get; set; }               // Number of units ordered
    public decimal Subtotal { get; set; }           // Total for this item (UnitPrice * Quantity)
    public decimal DiscountAmount { get; set; }     // Discount applied to this item
    public decimal FinalPrice { get; set; }         // Final price after discounts
}
