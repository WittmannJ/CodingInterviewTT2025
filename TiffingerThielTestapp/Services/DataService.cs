using System.Net.Http;
using System.Text.Json;
using TiffingerThielTestapp.Domain;

namespace TiffingerThielTestapp.Services
{
    public class DataService : IDataService
    {
        private readonly HttpClient _httpClient;
        private string _apiUrl;
        private int _productsLimit;

        public DataService(string apiUrl, int productsLimit)
        {
            this._apiUrl = apiUrl;
            this._productsLimit = productsLimit;
            _httpClient = new HttpClient();
        }

        public async Task<List<ProductDto>> GetProductsAsync()
        {
            string json = await _httpClient.GetStringAsync(this._apiUrl);

            List<ProductDto>? products = JsonSerializer
                .Deserialize<List<ProductDto>>(json)
                .Take(this._productsLimit)
                .ToList();

            return products;
        }


    }
}
