using Application.Features.Notifications;
using Domain;
using Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class NotificationService : INotificationService
    {
        private readonly ApplicationDbContext _context;

        public NotificationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(Notification newNotification)
        {
            await _context.Notifications.AddAsync(newNotification);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Notification>> GetAllAsync()
        {
            var notifications = await _context.Notifications.ToListAsync();
            if (notifications.Count > 0)
            {
                return notifications;
            }
            return [];
        }
    }
}
