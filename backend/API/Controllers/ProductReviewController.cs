using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductReviewController : ControllerBase
    {

        private readonly ProductReviewService _productReviewService;

        public ProductReviewController(ProductReviewService productReviewService)
        {
            _productReviewService = productReviewService;
        }

        [HttpGet("{productId}")]
        public async Task<ActionResult<IReadOnlyList<ProductReviewDtoOut>>> GetProductReviewById(int productId)
        {
            if (productId <= 0)
                return BadRequest("Invalid Product id");

            var productReviews = await _productReviewService.GetProductReviewAsync(productId);
            return Ok(productReviews);
        }

        [HttpPost("{productId}")]
        public async Task<IActionResult> PostReview(int productId, [FromBody] ProductReviewDtoIn productReviewDto)
        {
            if (productReviewDto == null || productReviewDto.Rating < 1 || productReviewDto.Rating > 5)
                return BadRequest("Invalid review data.");

            var review = await _productReviewService.SaveProductReview(productId, productReviewDto);
            return CreatedAtAction(nameof(PostReview), new { id = review.ReviewId }, review);
        }
    }
}
