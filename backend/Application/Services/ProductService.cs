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

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            return await _context.Products
                .Where(x => x.ProductId == id)
                .Select(x => new ProductDto
                {
                    Id = x.ProductId,
                    Name = x.Name,
                    Description = x.Description,
                    Price = x.Price
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<ProductDto>> GetProductsByCategoryAsync(int categoryId)
        {
            return await _context.Products
                .Where(x => x.CategoryId == categoryId)
                .Select(x => new ProductDto
                {
                    Id = x.ProductId,
                    Name = x.Name,
                    Description = x.Description,
                    Price = x.Price
                })
                .ToListAsync();
        }

        public async Task<List<ProductDto>> SearchProductsAsync(string searchTerm)
        {
            return await _context.Products
                .Where(x => x.Name.Contains(searchTerm) || x.Description.Contains(searchTerm))
                .Select(x => new ProductDto
                {
                    Id = x.ProductId,
                    Name = x.Name,
                    Description = x.Description,
                    Price = x.Price
                })
                .ToListAsync();
        }
    }
}
