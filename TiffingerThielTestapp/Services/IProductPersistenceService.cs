using TiffingerThielTestapp.Domain;

namespace TiffingerThielTestapp.Services
{
    public interface IProductPersistenceService
    {
        public Task SaveProductsAsync(List<ProductDto> productDtos);
    }
}