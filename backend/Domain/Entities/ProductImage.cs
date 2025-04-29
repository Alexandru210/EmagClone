using System;

namespace Domain.Entities;

public class ProductImage
{
    public int Id { get; set; }                     // Primary key
    public int ProductId { get; set; }              // Foreign key to associated product
    public Product Product { get; set; }            // Navigation property to product
    public string ImageUrl { get; set; }            // URL to full-size image
    public string ThumbnailUrl { get; set; }        // URL to thumbnail version
    public bool IsMain { get; set; }                // Flag for main/primary product image
    public int DisplayOrder { get; set; }           // Order for displaying multiple images
    public DateTime CreatedAt { get; set; }         // Timestamp of image upload
}
