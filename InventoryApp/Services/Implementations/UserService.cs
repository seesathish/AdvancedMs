using InventoryApp.Endpoints;
using InventoryApp.Services.Interfaces;
using ResponseWrapperLib.Models.Requests.Identity;
using ResponseWrapperLib.Models.Responses.Identity;
using ResponseWrapperLib.Wrappers;
using System.Net.Http.Json;

namespace InventoryApp.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly HttpClient _httpClient;
        private readonly GatewayEndpoints _gatewayEndpoints;

        public UserService(HttpClient httpClient, GatewayEndpoints gatewayEndpoints)
        {
            _httpClient = httpClient;
            _gatewayEndpoints = gatewayEndpoints;
        }

        public async Task<IResponseWrapper> ChangePasswordAsync(ChangePasswordRequest request)
        {
            var response = await _httpClient.PutAsJsonAsync(_gatewayEndpoints.UserEndpoints.ChangePassword, request);
            return await response.ToResponse();
        }

        public async Task<IResponseWrapper> ChangeUserStatusAsync(ChangeUserStatusRequest request)
        {
            var response = await _httpClient.PutAsJsonAsync(_gatewayEndpoints.UserEndpoints.ChangeStatus, request);
            return await response.ToResponse();
        }

        public async Task<IResponseWrapper<List<UserResponse>>> GetAllAsync()
        {
            var response = await _httpClient.GetAsync(_gatewayEndpoints.UserEndpoints.GetAll);
            return await response.ToResponse<List<UserResponse>>();
        }

        public async Task<IResponseWrapper<UserResponse>> GetByIdAsync(string userId)
        {
            var response = await _httpClient.GetAsync($"{_gatewayEndpoints.UserEndpoints.GetById}{userId}");
            return await response.ToResponse<UserResponse>();
        }

        public async Task<IResponseWrapper<List<UserRoleViewModel>>> GetRolesAsync(string userId)
        {
            var response = await _httpClient.GetAsync($"{_gatewayEndpoints.UserEndpoints.GetRoles}{userId}");
            return await response.ToResponse<List<UserRoleViewModel>>();
        }

        public async Task<IResponseWrapper> RegisterUserAsync(UserRegistrationRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync(_gatewayEndpoints.UserEndpoints.Register, request);
            return await response.ToResponse();
        }

        public async Task<IResponseWrapper> UpdateRolesAsync(UpdateUserRolesRequest request)
        {
            var response = await _httpClient.PutAsJsonAsync(_gatewayEndpoints.UserEndpoints.UpdateRoles, request);
            return await response.ToResponse();
        }

        public async Task<IResponseWrapper<string>> UpdateUserAsync(UpdateUserRequest request)
        {
            var response = await _httpClient.PutAsJsonAsync(_gatewayEndpoints.UserEndpoints.Update, request);
            return await response.ToResponse<string>();
        }
    }
}
