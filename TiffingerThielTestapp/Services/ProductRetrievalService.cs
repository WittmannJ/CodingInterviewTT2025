using Microsoft.EntityFrameworkCore;
using TiffingerThielTestapp.Database;
using TiffingerThielTestapp.Domain;

namespace TiffingerThielTestapp.Services
{
    public class ProductRetrievalService : IProductRetrievalService
    {
        private readonly ProductDbContext _dbContext;

        public ProductRetrievalService(ProductDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<ProductDto>> GetAllProductsAsync()
        {
            var products = await _dbContext.Products
            .Include(p => p.Attributes)
            .ToListAsync();

            var productDtos = products.Select(p => new ProductDto
            {
                Id = p.ApiId,
                Name = p.Name,
                Data = p.Attributes.ToDictionary(
                    attr => attr.Key,
                    attr => (object)attr.Value ?? string.Empty
                )
            }).ToList();

            return productDtos;
        }
    }
}
