using System;
using System.Collections.Generic;

namespace Domain.Entities;

public class User
{
    public int Id { get; set; }                     // Primary key
    public string Email { get; set; }               // User's email (used for login)
    public string PasswordHash { get; set; }        // Hashed password
    public string FirstName { get; set; }           // User's first name
    public string LastName { get; set; }            // User's last name
    public string PhoneNumber { get; set; }         // Contact phone number
    public bool EmailConfirmed { get; set; }        // Email verification status
    public bool PhoneConfirmed { get; set; }        // Phone verification status
    public bool TwoFactorEnabled { get; set; }      // 2FA status
    public DateTime CreatedAt { get; set; }         // Account creation date
    public DateTime? LastLogin { get; set; }        // Last login timestamp
    public bool IsActive { get; set; }              // Account status
    public string Avatar { get; set; }              // URL to profile picture
    
    // Navigation properties
    public ICollection<Address> Addresses { get; set; }          // User's saved addresses
    public ICollection<Order> Orders { get; set; }               // Order history
    public ICollection<ProductReview> Reviews { get; set; }      // User's product reviews
    public ICollection<Product> WishList { get; set; }          // Saved/favorite products
}
