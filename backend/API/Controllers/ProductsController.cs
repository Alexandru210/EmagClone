using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _productService;

        public ProductsController(ProductService productService)
        {
            _productService = productService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductInfoDto>> GetProduct(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);

            if (product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpGet("category/{categoryId}")]
        public async Task<ActionResult<PaginatedResult<ProductDto>>> GetProductsByCategory(int categoryId, [FromQuery] int page = 1, [FromQuery] int pageSize = 12)
        {
            var products = await _productService.GetProductsByCategoryAsync(categoryId, page, pageSize);

            return Ok(products);
        }

        [HttpGet()]
        public async Task<ActionResult<PaginatedResult<ProductDto>>> GetAllProducts([FromQuery] int page = 1, [FromQuery] int pageSize = 100)
        {
            var products = await _productService.GetAllProductsAsync(page, pageSize);

            return Ok(products);
        }



        [HttpGet("search")]
        public async Task<ActionResult<PaginatedResult<ProductDto>>> SearchProducts([FromQuery] string searchTerm, [FromQuery] int page = 1, [FromQuery] int pageSize = 12)
        {
            if (string.IsNullOrEmpty(searchTerm))
                return BadRequest("Search term is required");

            var products = await _productService.SearchProductsAsync(searchTerm, page, pageSize);

            return Ok(products);
        }

        [HttpGet("search/lucene")]
        public async Task<ActionResult<PaginatedResult<ProductDto>>> SearchLuceneProducts([FromQuery] string spec, [FromQuery] int page = 1, [FromQuery] int pageSize = 12)
        {
            if (string.IsNullOrEmpty(spec))
                return BadRequest("Search term is required");

            var products = await _productService.SearchLuceneProductsAsync(spec, page, pageSize);

            return Ok(products);
        }

        [HttpGet("featured")]
        public async Task<ActionResult<PaginatedResult<ProductDto>>> GetFeaturedProducts([FromQuery] int page = 1, [FromQuery] int pageSize = 12)
        {
            var products = await _productService.GetFeaturedProductsAsync(page, pageSize);

            return Ok(products);
        }
    }
}