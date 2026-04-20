using MassTransit;
using ResponseWrapperLib.Models.Requests.Products.Events;

namespace Application.Features.Notifications.Consumers
{
    public class ProductCreatedEventConsumer : IConsumer<ProductCreatedEvent>
    {
        private readonly IEmailSender _emailSender;

        public ProductCreatedEventConsumer(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }

        public async Task Consume(ConsumeContext<ProductCreatedEvent> context)
        {
            var productCreatedEventData = context.Message;

            #region Email sending
            await _emailSender.SendEmailAsync(productCreatedEventData, "New Product Alert", ["junianohmm6@gmail.com"], "Product Added Event");
            #endregion
        }
    }
}
