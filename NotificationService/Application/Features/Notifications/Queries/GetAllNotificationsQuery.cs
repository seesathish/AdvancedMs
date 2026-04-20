using Mapster;
using MediatR;
using ResponseWrapperLib.Models.Responses.Notifications;
using ResponseWrapperLib.Wrappers;

namespace Application.Features.Notifications.Queries
{
    public class GetAllNotificationsQuery : IRequest<ResponseWrapper<List<NotificationResponse>>>
    {
    }

    public class GetAllNotificationsQueryHandler : IRequestHandler<GetAllNotificationsQuery, ResponseWrapper<List<NotificationResponse>>>
    {
        private readonly INotificationService _notificationService;

        public GetAllNotificationsQueryHandler(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public async Task<ResponseWrapper<List<NotificationResponse>>> Handle(GetAllNotificationsQuery request, CancellationToken cancellationToken)
        {
            var notifications = await _notificationService.GetAllAsync();
            if (notifications.Count > 0)
            {
                var notificationResponses = notifications.Adapt<List<NotificationResponse>>();
                foreach (var notification in notificationResponses)
                {
                    notification.To = "hidden";
                }
                return await ResponseWrapper<List<NotificationResponse>>
                    .SuccessAsync(data: notificationResponses);
            }
            return await ResponseWrapper<List<NotificationResponse>>.FailAsync(message: "No Notifications were found.");
        }
    }
}
