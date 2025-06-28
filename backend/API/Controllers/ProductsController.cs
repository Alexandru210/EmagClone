using Application.DTOs;
using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _productService;

    public ProductsController(ProductService productService)
    {
        _productService = productService;
    }

    //[HttpGet]
    //public async Task<ActionResult<IReadOnlyList<Product>>> GetProducts()
    //{
    //    var products = await //_productRepository.ListAllAsync();
    //    return Ok(products);
    //}

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await _productService.GetByIdAsync(id);

        if (product == null) 
            return NotFound();
            
        return Ok(product);
    }

    //[HttpGet("category/{categoryId}")]
    //public async Task<ActionResult<IReadOnlyList<Product>>> GetProductsByCategory(int categoryId)
    //{
    //    var products = await //_productRepository.GetProductsByCategoryAsync(categoryId);
    //    return Ok(products);
    //}

    //[HttpGet("featured")]
    //public async Task<ActionResult<IReadOnlyList<Product>>> GetFeaturedProducts()
    //{
    //    var products = await //_productRepository.GetFeaturedProductsAsync();
    //    return Ok(products);
    //}

    //[HttpGet("search")]
    //public async Task<ActionResult<IReadOnlyList<Product>>> SearchProducts([FromQuery] string searchTerm)
    //{
    //    if (string.IsNullOrEmpty(searchTerm))
    //        return BadRequest("Search term is required");

    //    var products = await //_productRepository.SearchProductsAsync(searchTerm);
    //    return Ok(products);
    //}
}
