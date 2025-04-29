using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Product>> GetProductsByCategoryAsync(int categoryId)
    {
        return await _context.Products
            .Where(p => p.CategoryId == categoryId)
            .Include(p => p.Images)
            .Include(p => p.Specifications)
            .Include(p => p.Reviews)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Product>> GetFeaturedProductsAsync()
    {
        return await _context.Products
            .Where(p => p.IsFeatured)
            .Include(p => p.Images)
            .Include(p => p.Category)
            .ToListAsync();
    }

    public async Task<Product> GetProductWithDetailsAsync(int id)
    {
        return await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Images)
            .Include(p => p.Specifications)
            .Include(p => p.Reviews)
                .ThenInclude(r => r.User)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IReadOnlyList<Product>> SearchProductsAsync(string searchTerm)
    {
        return await _context.Products
            .Where(p => p.Name.Contains(searchTerm) || 
                       p.Description.Contains(searchTerm) ||
                       p.Brand.Contains(searchTerm) ||
                       p.Model.Contains(searchTerm))
            .Include(p => p.Images)
            .Include(p => p.Category)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Product>> GetProductsByIdsAsync(IEnumerable<int> ids)
    {
        return await _context.Products
            .Where(p => ids.Contains(p.Id))
            .Include(p => p.Images)
            .ToListAsync();
    }
}
