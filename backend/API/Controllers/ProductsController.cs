using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _productRepository;

    public ProductsController(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Product>>> GetProducts()
    {
        var products = await _productRepository.ListAllAsync();
        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetProduct(int id)
    {
        var product = await _productRepository.GetProductWithDetailsAsync(id);
        
        if (product == null) 
            return NotFound();
            
        return Ok(product);
    }

    [HttpGet("category/{categoryId}")]
    public async Task<ActionResult<IReadOnlyList<Product>>> GetProductsByCategory(int categoryId)
    {
        var products = await _productRepository.GetProductsByCategoryAsync(categoryId);
        return Ok(products);
    }

    [HttpGet("featured")]
    public async Task<ActionResult<IReadOnlyList<Product>>> GetFeaturedProducts()
    {
        var products = await _productRepository.GetFeaturedProductsAsync();
        return Ok(products);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IReadOnlyList<Product>>> SearchProducts([FromQuery] string searchTerm)
    {
        if (string.IsNullOrEmpty(searchTerm))
            return BadRequest("Search term is required");

        var products = await _productRepository.SearchProductsAsync(searchTerm);
        return Ok(products);
    }
}
