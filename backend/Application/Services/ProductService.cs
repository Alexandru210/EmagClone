using Application.DTOs;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class ProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ProductInfoDto?> GetProductByIdAsync(int productId)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Where(p => p.ProductId == productId)
                .Select(p => new ProductInfoDto
                {
                    Id = p.ProductId,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,

                    ImageFileNames = _context.ProductImages
                                    .AsNoTracking()
                                    .Where(img => img.ProductId == p.ProductId)
                                    .OrderBy(img => img.CreatedAt)
                                    .Select(img => img.FileName)
                                    .ToList(),

                    Reviews = _context.ProductReviews
                                    .AsNoTracking()
                                    .Where(r => r.ProductId == p.ProductId)
                                    .Join(
                                        _context.Users.AsNoTracking(),
                                        r => r.UserId,
                                        u => u.UserId,
                                        (r, u) => new ProductReviewDtoOut
                                        {
                                            FirstName = u.FirstName,
                                            LastName = u.LastName,
                                            Title = r.Title,
                                            Content = r.Content,
                                            Rating = r.Rating
                                        }
                                    )
                                    .ToList()
                })
                .FirstOrDefaultAsync();

            return product;
        }

        public async Task<PaginatedResult<ProductDto>> GetProductsByCategoryAsync(int categoryId, int page, int pageSize)
        {
            var query = _context.Products
                .AsNoTracking()
                .Where(x => x.CategoryId == categoryId);

            var totalCount = await query.CountAsync();

            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new ProductDto
                {
                    Id = x.ProductId,
                    Name = x.Name,
                    Description = x.Description,
                    Price = x.Price
                })
                .ToListAsync();

            return new PaginatedResult<ProductDto>
            {
                Items = products,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<PaginatedResult<ProductDto>> SearchProductsAsync(string searchTerm, int page, int pageSize)
        {
            var query = _context.Products
                .AsNoTracking()
                .Where(x => x.Name.Contains(searchTerm) || x.Description.Contains(searchTerm));

            var totalCount = await query.CountAsync();

            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new ProductDto
                {
                    Id = x.ProductId,
                    Name = x.Name,
                    Description = x.Description,
                    Price = x.Price
                })
                .ToListAsync();

            return new PaginatedResult<ProductDto>
            {
                Items = products,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<PaginatedResult<ProductDto>> GetFeaturedProductsAsync(int page, int pageSize)
        {
            var query = _context.Products
                .AsNoTracking()
                .Where(x => x.IsFeatured);

            var totalCount = await query.CountAsync();

            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new ProductDto
                {
                    Id = x.ProductId,
                    Name = x.Name,
                    Description = x.Description,
                    Price = x.Price
                })
                .ToListAsync();

            return new PaginatedResult<ProductDto>
            {
                Items = products,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
    }
}
