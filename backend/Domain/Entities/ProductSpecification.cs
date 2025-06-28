namespace Domain.Entities;

public class ProductSpecification
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string Key { get; set; }                 // Specification name (e.g., "Screen Size", "RAM")
    public string Value { get; set; }               // Specification value (e.g., "15.6 inch", "16GB")
    public string Group { get; set; }               // Group name for organizing specs (e.g., "Technical", "Physical")
    public int DisplayOrder { get; set; }           // Order within the group
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
