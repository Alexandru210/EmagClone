using System;

namespace Domain.Entities;

public class Address
{
    public int Id { get; set; }                     // Primary key
    public int UserId { get; set; }                 // Foreign key to user
    public User User { get; set; }                  // Navigation property to user
    public string Name { get; set; }                // Address name/label (e.g., "Home", "Office")
    public string Street { get; set; }              // Street address
    public string City { get; set; }                // City
    public string County { get; set; }              // County/State/Province
    public string PostalCode { get; set; }          // ZIP/Postal code
    public string Country { get; set; }             // Country
    public string PhoneNumber { get; set; }         // Contact phone for this address
    public bool IsDefault { get; set; }             // Whether this is the default shipping address
    public DateTime CreatedAt { get; set; }         // Creation timestamp
    public DateTime? UpdatedAt { get; set; }        // Last update timestamp
}
