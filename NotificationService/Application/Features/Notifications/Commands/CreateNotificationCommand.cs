using Domain;
using Mapster;
using MediatR;
using ResponseWrapperLib.Models.Requests.Notifications;
using ResponseWrapperLib.Wrappers;

namespace Application.Features.Notifications.Commands
{
    public class CreateNotificationCommand : IRequest<IResponseWrapper>
    {
        public CreateNotificationRequest CreateNotification { get; set; }
    }

    public class CreateNotificationCommandHandler : IRequestHandler<CreateNotificationCommand, IResponseWrapper>
    {
        private readonly INotificationService _notificationService;

        public CreateNotificationCommandHandler(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public async Task<IResponseWrapper> Handle(CreateNotificationCommand request, CancellationToken cancellationToken)
        {
            var newNotification = request.CreateNotification.Adapt<Notification>();
            await _notificationService.CreateAsync(newNotification);
            return await ResponseWrapper.SuccessAsync(message: "Notification created successfully.");
        }
    }
}
