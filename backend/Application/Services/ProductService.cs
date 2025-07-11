using Application.DTOs;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class ProductService
    {
        private readonly AppDbContext _context;
        private readonly LuceneIndexService _luceneService;

        public ProductService(AppDbContext context, LuceneIndexService luceneService)
        {
            _context = context;
            _luceneService = luceneService;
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
                    CategoryId = p.CategoryId,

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

        public async Task<PaginatedResult<ProductDto>> GetAllProductsAsync(int page, int pageSize)
        {
            var query = _context.Products.AsNoTracking();

            var totalCount = await query.CountAsync();

            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductDto
                {
                    Id = p.ProductId,
                    Name = p.Name,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                    ImageFileName = _context.ProductImages
                                        .Where(img => img.ProductId == p.ProductId)
                                        .OrderBy(img => img.CreatedAt)
                                        .Select(img => img.FileName)
                                        .FirstOrDefault()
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

        public async Task<PaginatedResult<ProductDto>> GetProductsByCategoryAsync(int categoryId, int page, int pageSize)
        {
            var query = _context.Products
                .AsNoTracking()
                .Where(p => p.CategoryId == categoryId);

            var totalCount = await query.CountAsync();

            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductDto
                {
                    Id = p.ProductId,
                    Name = p.Name,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                    ImageFileName = _context.ProductImages
                                    .Where(img => img.ProductId == p.ProductId)
                                    .OrderBy(img => img.CreatedAt)
                                    .Select(img => img.FileName)
                                    .FirstOrDefault()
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
                .Where(p => p.Name.Contains(searchTerm) || p.Description.Contains(searchTerm));

            var totalCount = await query.CountAsync();

            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductDto
                {
                    Id = p.ProductId,
                    Name = p.Name,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                    ImageFileName = _context.ProductImages
                                    .Where(img => img.ProductId == p.ProductId)
                                    .OrderBy(img => img.CreatedAt)
                                    .Select(img => img.FileName)
                                    .FirstOrDefault()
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

        public async Task<PaginatedResult<ProductDto>> SearchLuceneProductsAsync(string spec, int page, int pageSize)
        {
            var productIds = _luceneService.SearchProductIdsBySpec(spec, page, pageSize);

            var query = _context.Products
                .AsNoTracking()
                .Where(p => productIds.Contains(p.ProductId));

            var totalCount = await query.CountAsync();

            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductDto
                {
                    Id = p.ProductId,
                    Name = p.Name,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                    ImageFileName = _context.ProductImages
                                    .Where(img => img.ProductId == p.ProductId)
                                    .OrderBy(img => img.CreatedAt)
                                    .Select(img => img.FileName)
                                    .FirstOrDefault()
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
                .Where(p => p.IsFeatured);

            var totalCount = await query.CountAsync();

            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductDto
                {
                    Id = p.ProductId,
                    Name = p.Name,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                    ImageFileName = _context.ProductImages
                                    .Where(img => img.ProductId == p.ProductId)
                                    .OrderBy(img => img.CreatedAt)
                                    .Select(img => img.FileName)
                                    .FirstOrDefault()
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
