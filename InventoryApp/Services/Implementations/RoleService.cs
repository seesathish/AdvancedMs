using InventoryApp.Endpoints;
using InventoryApp.Services.Interfaces;
using ResponseWrapperLib.Models.Requests.Identity;
using ResponseWrapperLib.Models.Responses.Identity;
using ResponseWrapperLib.Wrappers;
using System.Net.Http.Json;

namespace InventoryApp.Services.Implementations
{
    public class RoleService : IRoleService
    {
        private readonly HttpClient _httpClient;
        private readonly GatewayEndpoints _gatewayEndpoints;

        public RoleService(HttpClient httpClient, GatewayEndpoints gatewayEndpoints)
        {
            _httpClient = httpClient;
            _gatewayEndpoints = gatewayEndpoints;
        }

        public async Task<IResponseWrapper<string>> CreateAsync(CreateRoleRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync(_gatewayEndpoints.RoleEndpoints.Create, request);
            return await response.ToResponse<string>();
        }

        public async Task<IResponseWrapper<string>> DeleteAsync(string roleId)
        {
            var response = await _httpClient.DeleteAsync($"{_gatewayEndpoints.RoleEndpoints.Delete}{roleId}");
            return await response.ToResponse<string>();
        }

        public async Task<IResponseWrapper<RoleClaimResponse>> GetPermissionsAsync(string roleId)
        {
            var response = await _httpClient.GetAsync($"{_gatewayEndpoints.RoleEndpoints.GetPermissions}{roleId}");
            return await response.ToResponse<RoleClaimResponse>();
        }

        public async Task<IResponseWrapper<List<RoleResponse>>> GetRolesAsync()
        {
            var response = await _httpClient.GetAsync(_gatewayEndpoints.RoleEndpoints.GetAll);
            return await response.ToResponse<List<RoleResponse>>();
        }

        public async Task<IResponseWrapper<string>> UpdateAsync(UpdateRoleRequest request)
        {
            var response = await _httpClient.PutAsJsonAsync(_gatewayEndpoints.RoleEndpoints.Update, request);
            return await response.ToResponse<string>();
        }

        public async Task<IResponseWrapper<string>> UpdatePermissionsAsync(UpdateRoleClaimsRequest request)
        {
            var response = await _httpClient.PutAsJsonAsync(_gatewayEndpoints.RoleEndpoints.UpdatePermissions, request);
            return await response.ToResponse<string>();
        }
    }
}
