namespace Application.DTOs
{
    public class ProductSpecificationDtoOut
    {
        public int Id { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public string Group { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class ProductSpecificationDtoIn
    {
        public string Key { get; set; } = default!;
        public string Value { get; set; } = default!;
        public string Group { get; set; } = default!;
        public int DisplayOrder { get; set; } = default!;
    }
}
