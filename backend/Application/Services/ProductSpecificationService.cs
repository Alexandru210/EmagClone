using Application.DTOs;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class ProductSpecificationService
    {
        private readonly AppDbContext _context;

        public ProductSpecificationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductSpecificationDtoOut>> GetSpecsAsync(int productId)
        {
            var specs = await _context.ProductSpecifications
                    .AsNoTracking()
                    .Where(s => s.ProductId == productId)
                    .Select(s => new ProductSpecificationDtoOut
                    {
                        Id = s.Id,
                        Key = s.Key,
                        Value = s.Value,
                        Group = s.Group,
                        DisplayOrder = s.DisplayOrder
                    })
                    .ToListAsync();

            return specs;
        }

        public async Task<ProductSpecification> AddSpecAsync(int productId, ProductSpecificationDtoIn specDto)
        {
            var spec = new ProductSpecification
            {
                ProductId = productId,
                Key = specDto.Key,
                Value = specDto.Value,
                Group = specDto.Group,
                DisplayOrder = specDto.DisplayOrder
            };

            _context.ProductSpecifications.Add(spec);
            await _context.SaveChangesAsync();

            return spec;
        }
    }
}