namespace Domain.Entities;

public class ProductImage
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string FileName { get; set; }
    public DateTime CreatedAt { get; set; }
}
