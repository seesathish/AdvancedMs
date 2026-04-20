using Application.Features.InventoryItems.Commands;
using MassTransit;
using MediatR;
using ResponseWrapperLib.Models.Requests.Products.Events;

namespace Application.Features.InventoryItems.Consumers
{
    public class ProductDeletedEventConsumer : IConsumer<ProductDeletedEvent>
    {
        private readonly ISender _sender;

        public ProductDeletedEventConsumer(ISender sender)
        {
            _sender = sender;
        }

        public async Task Consume(ConsumeContext<ProductDeletedEvent> context)
        {
            Console.WriteLine($"Message with ID: {context.MessageId} is consumed\n");

            await _sender.Send(new ChangeInventoryItemsStatusCommand
            {
                ChangeInventoryItemStatus = new()
                {
                    Id = context.Message.Id,
                    Status = "Removed"
                }
            });
        }
    }
}
