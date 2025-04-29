using System;
using System.Collections.Generic;
using Domain.Enums;

namespace Domain.Entities;

public class Order
{
    public int Id { get; set; }                     // Primary key
    public string OrderNumber { get; set; }         // Unique order identifier (for customer reference)
    public int UserId { get; set; }                 // Foreign key to user
    public User User { get; set; }                  // Navigation property to user
    public int ShippingAddressId { get; set; }      // Foreign key to shipping address
    public Address ShippingAddress { get; set; }    // Navigation property to shipping address
    public int? BillingAddressId { get; set; }      // Foreign key to billing address (if different)
    public Address BillingAddress { get; set; }     // Navigation property to billing address
    public OrderStatus Status { get; set; }         // Current order status
    public PaymentStatus PaymentStatus { get; set; } // Payment status
    public PaymentMethod PaymentMethod { get; set; } // Payment method used
    public decimal SubTotal { get; set; }           // Sum of all items before tax/shipping
    public decimal ShippingCost { get; set; }       // Shipping cost
    public decimal TaxAmount { get; set; }          // Tax amount
    public decimal TotalAmount { get; set; }        // Final total including shipping and tax
    public string TrackingNumber { get; set; }      // Shipping tracking number
    public DateTime CreatedAt { get; set; }         // Order placement date
    public DateTime? UpdatedAt { get; set; }        // Last status update
    public DateTime? ShippedAt { get; set; }        // Shipping date
    public DateTime? DeliveredAt { get; set; }      // Delivery date
    
    public ICollection<OrderItem> Items { get; set; }    // Order items
}
