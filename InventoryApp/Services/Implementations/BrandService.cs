using InventoryApp.Endpoints;
using InventoryApp.Services.Interfaces;
using ResponseWrapperLib.Models.Requests.Products;
using ResponseWrapperLib.Models.Responses.Products;
using ResponseWrapperLib.Wrappers;
using System.Net.Http.Json;

namespace InventoryApp.Services.Implementations
{
    public class BrandService : IBrandService
    {
        private readonly HttpClient _httpClient;
        private readonly GatewayEndpoints _gatewayEndpoints;

        public BrandService(HttpClient httpClient, GatewayEndpoints gatewayEndpoints)
        {
            _httpClient = httpClient;
            _gatewayEndpoints = gatewayEndpoints;
        }


        public async Task<IResponseWrapper> CreateAsync(CreateBrandRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync(_gatewayEndpoints.BrandEndpoints.Create, request);
            return await response.ToResponse<int>();
        }

        public async Task<IResponseWrapper> UpdateAsync(UpdateBrandRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync(_gatewayEndpoints.BrandEndpoints.Create, request);
            return await response.ToResponse<BrandResponse>();
        }
    }
}
