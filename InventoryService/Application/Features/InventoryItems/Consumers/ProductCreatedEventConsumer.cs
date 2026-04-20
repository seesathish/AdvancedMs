using Application.Features.InventoryItems.Commands;
using MassTransit;
using MediatR;
using ResponseWrapperLib.Models.Requests.Inventories;
using ResponseWrapperLib.Models.Requests.Products.Events;

namespace Application.Features.InventoryItems.Consumers
{
    public class ProductCreatedEventConsumer : IConsumer<ProductCreatedEvent>
    {
        private readonly ISender _sender;

        public ProductCreatedEventConsumer(ISender sender)
        {
            _sender = sender;
        }

        public async Task Consume(ConsumeContext<ProductCreatedEvent> context)
        {
            var productCreatedEventData = context.Message;

            Console.WriteLine($"Message with ID: {context.MessageId} is consumed\n");
            Console.WriteLine($"Product ID: {productCreatedEventData.Id}\nName: " +
                $"{productCreatedEventData.Name}\n Quantity: {productCreatedEventData.Quantity}");

            var response = await _sender.Send(new CreateInventoryItemCommand
            {
                CreateInventoryItems = GenerateCreateInventoryItems(productCreatedEventData)
            });
            //return Task.CompletedTask;
        }

        private static List<CreateInventoryItemRequest> GenerateCreateInventoryItems(ProductCreatedEvent productCreatedEvent)
        {
            var items = new List<CreateInventoryItemRequest>();

            for (int i = 0; i < productCreatedEvent.Quantity; i++)
            {
                items.Add(new()
                {
                    ProductId = productCreatedEvent.Id,
                    Status = "InStock",
                    Barcode = GenerateUniqueBarcode(productCreatedEvent.Id)
                });
            }
            return items;
        }

        private static string GenerateUniqueBarcode(int productId)
        {
            string uniquePart = DateTime.UtcNow.ToString("yyyyMMddHHmmssfff") + "-" + 
                Guid.NewGuid().ToString("N")[..6].ToUpper();

            return $"{productId}-{uniquePart}";
        }
    }
}
