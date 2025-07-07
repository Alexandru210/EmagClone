using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PhotoController : ControllerBase
    {
        private readonly PhotoService _photoService;

        public PhotoController(PhotoService photoService)
        {
            _photoService = photoService;
        }

        [HttpPost("upload/{productId}")]
        public async Task<IActionResult> Upload(IFormFile file, int productId)
        {
            try
            {
                var result = await _photoService.SaveProductImageAsync(file, productId, HttpContext.RequestAborted);
                return Ok(new { filePath = result });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while uploading the file.");
            }
        }

        [HttpDelete("{fileName}")]
        public async Task<IActionResult> Delete(string fileName)
        {
            try
            {
                var result = await _photoService.DeleteProductImageAsync(fileName);

                if (result)
                {
                    return Ok();
                }
                return NotFound("File not found or could not be deleted.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while deleting the file.");
            }
        }
    }
}
