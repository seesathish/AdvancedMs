using InventoryApp.Endpoints;
using InventoryApp.Services.Interfaces;
using ResponseWrapperLib.Models.Requests.Products;
using ResponseWrapperLib.Models.Responses.Products;
using ResponseWrapperLib.Wrappers;
using System.Net.Http.Json;

namespace InventoryApp.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly HttpClient _httpClient;
        private readonly GatewayEndpoints _gatewayEndpoints;

        public ProductService(HttpClient httpClient, GatewayEndpoints gatewayEndpoints)
        {
            _httpClient = httpClient;
            _gatewayEndpoints = gatewayEndpoints;
        }

        public async Task<IResponseWrapper<int>> CreateAsync(CreateProductRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync(_gatewayEndpoints.ProductEndpoints.Create, request);
            return await response.ToResponse<int>();
        }

        public async Task<IResponseWrapper> DeleteAsync(int productId)
        {
            var response = await _httpClient.DeleteAsync($"{_gatewayEndpoints.ProductEndpoints.Delete}{productId}");
            return await response.ToResponse<int>();
        }

        public async Task<IResponseWrapper<List<ProductResponse>>> GetAllAsync()
        {
            var response = await _httpClient.GetAsync(_gatewayEndpoints.ProductEndpoints.GetAll);
            return await response.ToResponse<List<ProductResponse>>();
        }

        public async Task<IResponseWrapper<ProductResponse>> GetByIdAsync(int productId)
        {
            var response = await _httpClient.GetAsync($"{_gatewayEndpoints.ProductEndpoints.GetById}{productId}");
            return await response.ToResponse<ProductResponse>();
        }

        public async Task<IResponseWrapper<ProductResponse>> UpdateAsync(UpdateProductRequest request)
        {
            var response = await _httpClient.PutAsJsonAsync(_gatewayEndpoints.ProductEndpoints.Update, request);
            return await response.ToResponse<ProductResponse>();
        }
    }
}
