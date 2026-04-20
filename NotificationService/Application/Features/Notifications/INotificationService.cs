using Domain;

namespace Application.Features.Notifications
{
    public interface INotificationService
    {
        Task CreateAsync(Notification newNotification);
        Task<List<Notification>> GetAllAsync();
    }
}
