using Domain;
using Mapster;
using MediatR;
using ResponseWrapperLib.Models.Requests.Inventories;
using ResponseWrapperLib.Wrappers;

namespace Application.Features.InventoryItems.Commands
{
    public class CreateInventoryItemCommand : IRequest<IResponseWrapper>
    {
        public List<CreateInventoryItemRequest> CreateInventoryItems { get; set; } = [];
    }

    public class CreateInventoryItemCommandHandler : IRequestHandler<CreateInventoryItemCommand, IResponseWrapper>
    {
        private readonly IInventoryItemService _inventoryItemService;

        public CreateInventoryItemCommandHandler(IInventoryItemService inventoryItemService)
        {
            _inventoryItemService = inventoryItemService;
        }

        public async Task<IResponseWrapper> Handle(CreateInventoryItemCommand request, CancellationToken cancellationToken)
        {
            var mappedItems = request.CreateInventoryItems.Adapt<List<InventoryItem>>();

            foreach (var mappedItem in mappedItems)
            {
                mappedItem.CreatedOn = DateTime.UtcNow;
            }

            await _inventoryItemService.CreateItemsAsync(mappedItems);
            return await ResponseWrapper.SuccessAsync(message: "Inventory Items created successfully.");
        }
    }
}
