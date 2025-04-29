using Domain.Entities;

namespace Application.Interfaces;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<IReadOnlyList<Product>> GetProductsByCategoryAsync(int categoryId);
    Task<IReadOnlyList<Product>> GetFeaturedProductsAsync();
    Task<Product> GetProductWithDetailsAsync(int id);
    Task<IReadOnlyList<Product>> SearchProductsAsync(string searchTerm);
    Task<IReadOnlyList<Product>> GetProductsByIdsAsync(IEnumerable<int> ids);
}
