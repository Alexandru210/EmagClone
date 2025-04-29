using System;

namespace Domain.Entities;

public class ProductReview
{
    public int Id { get; set; }                     // Primary key
    public int ProductId { get; set; }              // Foreign key to product
    public Product Product { get; set; }            // Navigation property to product
    public int UserId { get; set; }                 // Foreign key to user who wrote review
    public User User { get; set; }                  // Navigation property to user
    public string Title { get; set; }               // Review title
    public string Content { get; set; }             // Review content
    public int Rating { get; set; }                 // Rating (1-5 stars)
    public bool IsVerifiedPurchase { get; set; }    // Whether reviewer actually bought the product
    public int LikesCount { get; set; }            // Number of helpful votes
    public bool IsApproved { get; set; }           // Moderation status
    public DateTime CreatedAt { get; set; }         // Review submission date
    public DateTime? UpdatedAt { get; set; }        // Last edit date
}
