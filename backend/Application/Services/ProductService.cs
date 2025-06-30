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

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _context.Products
                .Where(x => x.ProductId == id)
                .Select(x => new ProductDto
                {
                    Id = x.ProductId,
                    Name = x.Name,
                    Description = x.Description,
                    Price = x.Price,
                    ImageFileNames = new List<string>()
                })
                .FirstOrDefaultAsync();

            if (product != null)
            {
                product.ImageFileNames = await _context.ProductImages
                    .Where(img => img.ProductId == id)
                    .Select(img => img.FileName)
                    .ToListAsync();
        }

            return product;
        }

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
