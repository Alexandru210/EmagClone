namespace Application.DTOs
{
    public class ProductReviewDtoIn
    {
        public int ProductId { get; set; }
        public int UserId { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public int Rating { get; set; }
    }

    public class ProductReviewDtoOut
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public int Rating { get; set; }
    }
}
