using TiffingerThielTestapp.Domain;

namespace TiffingerThielTestapp.Services
{
    public interface IProductRetrievalService
    {
        public Task<List<ProductDto>> GetAllProductsAsync();
    }
}