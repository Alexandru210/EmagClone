using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductSpecificationController : ControllerBase
    {
        private readonly ProductSpecificationService _specsService;

        public ProductSpecificationController(ProductSpecificationService specsService)
        {
            _specsService = specsService;
        }

        [HttpGet("{productId}")]
        public async Task<ActionResult<ProductSpecificationDtoOut>> GetSpecs(int productId)
        {
            var specs = await _specsService.GetSpecsAsync(productId);

            if (specs == null)
                return NotFound();

            return Ok(specs);
        }

        [HttpPost("{productId}")]
        public async Task<ActionResult> AddSpec(int productId, [FromBody] ProductSpecificationDtoIn specDto)
        {
            var created = await _specsService.AddSpecAsync(productId, specDto);
            //todo
            //lucene.AddOrUpdateDocument(product, itsSpecs);
            //lucene.RebuildIndex(allProducts, allSpecs);

            return CreatedAtAction(nameof(AddSpec), new { id = created.Id }, created);
        }
    }
}
