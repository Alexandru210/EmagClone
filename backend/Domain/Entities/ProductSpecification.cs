using System;

namespace Domain.Entities;

public class ProductSpecification
{
    public int Id { get; set; }                     // Primary key
    public int ProductId { get; set; }              // Foreign key to product
    public Product Product { get; set; }            // Navigation property to product
    public string Key { get; set; }                 // Specification name (e.g., "Screen Size", "RAM")
    public string Value { get; set; }               // Specification value (e.g., "15.6 inch", "16GB")
    public string Group { get; set; }               // Group name for organizing specs (e.g., "Technical", "Physical")
    public int DisplayOrder { get; set; }           // Order within the group
    public DateTime CreatedAt { get; set; }         // Creation timestamp
    public DateTime? UpdatedAt { get; set; }        // Last update timestamp
}
