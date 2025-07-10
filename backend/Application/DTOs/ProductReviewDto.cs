namespace Application.DTOs
{
    public class ProductReviewDtoIn
    {
        public int UserId { get; set; } = default!;
        public string? Title { get; set; } = default!;
        public string? Content { get; set; } = default!;
        public int Rating { get; set; } = default!;
    }

    public class ProductReviewDtoOut
    {
        public int ReviewId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public int Rating { get; set; }
    }
}
