using InventoryApp.Endpoints;
using InventoryApp.Services.Interfaces;
using ResponseWrapperLib.Models.Requests.Inventories;
using ResponseWrapperLib.Models.Responses.Inventories;
using ResponseWrapperLib.Wrappers;
using System.Net.Http.Json;

namespace InventoryApp.Services.Implementations
{
    public class InventoryService : IInventoryService
    {
        private readonly HttpClient _httpClient;
        private readonly GatewayEndpoints _gatewayEndpoints;

        public InventoryService(HttpClient httpClient, GatewayEndpoints gatewayEndpoints)
        {
            _httpClient = httpClient;
            _gatewayEndpoints = gatewayEndpoints;
        }

        public async Task<IResponseWrapper> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"{_gatewayEndpoints.InventoryEndpoints.Delete}{id}");
            return await response.ToResponse();
        }

        public async Task<IResponseWrapper<List<InventoryItemResponse>>> GetAllAsync()
        {
            var response = await _httpClient.GetAsync(_gatewayEndpoints.InventoryEndpoints.GetAll);
            return await response.ToResponse<List<InventoryItemResponse>>();
        }

        public async Task<IResponseWrapper<InventoryItemResponse>> GetByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"{_gatewayEndpoints.InventoryEndpoints.GetById}{id}");
            return await response.ToResponse<InventoryItemResponse>();
        }

        public async Task<IResponseWrapper<List<InventoryItemResponse>>> GetItemsByProductIdAsync(int productId)
        {
            var response = await _httpClient.GetAsync($"{_gatewayEndpoints.InventoryEndpoints.GetByProductId}{productId}");
            return await response.ToResponse<List<InventoryItemResponse>>();
        }

        public async Task<IResponseWrapper> UpdateAsync(ChangeInventoryItemStatusRequest request)
        {
            var response = await _httpClient.PutAsJsonAsync(_gatewayEndpoints.InventoryEndpoints.GetByProductId, request);
            return await response.ToResponse();
        }
    }
}
