using InventoryApp.Endpoints;
using InventoryApp.Services.Interfaces;
using ResponseWrapperLib.Models.Responses.Notifications;
using ResponseWrapperLib.Wrappers;

namespace InventoryApp.Services.Implementations
{
    public class NotificationService : INotificationService
    {
        private readonly HttpClient _httpClient;
        private readonly GatewayEndpoints _gatewayEndpoints;

        public NotificationService(HttpClient httpClient, GatewayEndpoints gatewayEndpoints)
        {
            _httpClient = httpClient;
            _gatewayEndpoints = gatewayEndpoints;
        }

        public async Task<IResponseWrapper<List<NotificationResponse>>> GetAllAsync()
        {
            var response = await _httpClient.GetAsync(_gatewayEndpoints.NotificationEndpoints.GetAll);
            return await response.ToResponse<List<NotificationResponse>>();
        }
    }
}
