using TiffingerThielTestapp.Domain;

namespace TiffingerThielTestapp.Services
{
    public interface IDataService
    {
        public Task<List<ProductDto>> GetProductsAsync();
    }
}
