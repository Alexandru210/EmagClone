using Application.DTOs;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class ProductReviewService
    {
        private readonly AppDbContext _context;

        public ProductReviewService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<ProductReviewDtoOut>> GetProductReviewAsync(int productId)
        {
            var productReviews = await (from pr in _context.ProductReviews.AsNoTracking()
                                        join u in _context.Users.AsNoTracking()
                                            on pr.UserId equals u.UserId
                                        where pr.ProductId == productId
                                        select new ProductReviewDtoOut
                                        {
                                            ReviewId = pr.ReviewId,
                                            FirstName = u.FirstName,
                                            LastName = u.LastName,
                                            Title = pr.Title,
                                            Content = pr.Content,
                                            Rating = pr.Rating
                                        })
                                        .ToListAsync();

            return productReviews;
        }

        public async Task<ProductReview> SaveProductReview(int productId, ProductReviewDtoIn productReviewDto)
        {
            var review = new ProductReview
            {
                ProductId = productId,
                UserId = productReviewDto.UserId,
                Title = productReviewDto.Title,
                Content = productReviewDto.Content,
                Rating = productReviewDto.Rating,
            };

            _context.ProductReviews.Add(review);
            await _context.SaveChangesAsync();

            return review;
        }
    }
}
