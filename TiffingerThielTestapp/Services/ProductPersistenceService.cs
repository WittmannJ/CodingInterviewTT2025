using Microsoft.EntityFrameworkCore;
using TiffingerThielTestapp.Database;
using TiffingerThielTestapp.Domain;

namespace TiffingerThielTestapp.Services
{
    public class ProductPersistenceService : IProductPersistenceService
    {
        private readonly ProductDbContext _dbContext;

        public ProductPersistenceService(ProductDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task SaveProductsAsync(List<ProductDto> productDtos)
        {
            if (productDtos == null || !productDtos.Any())
                return;

            bool hasExistingProducts = await _dbContext.Products.AnyAsync();
            if (hasExistingProducts)
            {
                // If products already exist, clear the existing ones
                _dbContext.Products.RemoveRange(_dbContext.Products);
                await _dbContext.SaveChangesAsync();
            }


            var products = productDtos.Select(dto => new Product
            {
                ApiId = dto.Id,
                Name = dto.Name,
                Attributes = dto.Data?.Select(kvp => new ProductAttribute
                {
                    Key = kvp.Key,
                    Value = kvp.Value?.ToString() ?? ""
                }).ToList() ?? new List<ProductAttribute>()
            }).ToList();

            if (products == null || !productDtos.Any())
                return;

            _dbContext.Products.AddRange(products);
            await _dbContext.SaveChangesAsync();
        }
    }
}
