using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class PhotoService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public PhotoService(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _webHostEnvironment = environment;
        }

        public async Task<string> SaveProductImageAsync(IFormFile file, int productId, CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("File cannot be null or empty.");
            }

            // Validate file type
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension))
            {
                throw new ArgumentException("Invalid file type. Only jpg, jpeg, png, and gif are allowed.");
            }

            // Generate unique filename
            var fileName = $"{Guid.NewGuid()}{fileExtension}";

            // Create path to wwwroot/uploads
            var uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
            var filePath = Path.Combine(uploadPath, fileName);

            // Ensure uploads directory exists
            Directory.CreateDirectory(uploadPath);

            // Save the file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream, cancellationToken);
            }

            var productImage = new ProductImage
            {
                ProductId = productId,
                FileName = fileName,
                CreatedAt = DateTime.UtcNow
            };

            // Save the product image details to the database
            _context.ProductImages.Add(productImage);
            await _context.SaveChangesAsync(cancellationToken);

            // Return the relative path that can be used in URLs
            return Path.Combine("uploads", fileName);
        }

        public async Task<bool> DeleteProductImageAsync(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                throw new ArgumentException("File name cannot be null or empty.");
            }

            // Create the full path of the file
            var fullPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", fileName);

            // Verify the file exists and is within the uploads directory
            if (!File.Exists(fullPath) || !fullPath.StartsWith(Path.Combine(_webHostEnvironment.WebRootPath, "uploads")))
            {
                throw new ArgumentException("File not found or invalid path.");
            }

            try
            {
                // Delete the file from disk
                File.Delete(fullPath);

                // Remove the record from the database
                var productImage = await _context.ProductImages
                    .FirstOrDefaultAsync(pi => pi.FileName == fileName);

                if (productImage != null)
                {
                    _context.ProductImages.Remove(productImage);
                    await _context.SaveChangesAsync();
                }

                return true;
            }
            catch (IOException)
            {
                return false;
            }
        }
    }
}
