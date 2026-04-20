using ResponseWrapperLib.Models.Responses.Notifications;
using ResponseWrapperLib.Wrappers;

namespace InventoryApp.Services.Interfaces
{
    public interface INotificationService : IScoped
    {
        Task<IResponseWrapper<List<NotificationResponse>>> GetAllAsync();
    }
}
