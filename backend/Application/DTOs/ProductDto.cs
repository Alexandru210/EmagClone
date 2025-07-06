namespace Application.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string? ImageFileNames { get; set; }
    }

    public class ProductInfoDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public List<string>? ImageFileNames { get; set; }
        public List<ProductReviewDtoOut>? Reviews { get; set; }
    }
}
