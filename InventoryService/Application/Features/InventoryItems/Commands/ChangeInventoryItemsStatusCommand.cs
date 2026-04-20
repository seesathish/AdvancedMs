using MediatR;
using ResponseWrapperLib.Models.Requests.Inventories;
using ResponseWrapperLib.Wrappers;

namespace Application.Features.InventoryItems.Commands
{
    public class ChangeInventoryItemsStatusCommand : IRequest<IResponseWrapper>
    {
        public ChangeInventoryItemStatusRequest ChangeInventoryItemStatus { get; set; }
    }

    public class ChangeInventoryItemsStatusCommandHandler : IRequestHandler<ChangeInventoryItemsStatusCommand, IResponseWrapper>
    {
        private readonly IInventoryItemService _inventoryItemService;

        public ChangeInventoryItemsStatusCommandHandler(IInventoryItemService inventoryItemService)
        {
            _inventoryItemService = inventoryItemService;
        }

        public async Task<IResponseWrapper> Handle(ChangeInventoryItemsStatusCommand request, CancellationToken cancellationToken)
        {
            var inventoryItems = await _inventoryItemService.GetItemsByProductIdAsync(request.ChangeInventoryItemStatus.Id);
            if (inventoryItems.Count > 0)
            {
                // Update status
                foreach (var item in inventoryItems)
                {
                    item.Status = request.ChangeInventoryItemStatus.Status;
                }

                await _inventoryItemService.ChangeItemStatusAsync(inventoryItems);
                return await ResponseWrapper.SuccessAsync(message: "Inventory Items marked Removed");
            }
            return await ResponseWrapper
                .FailAsync(message: $"No Inventory Items were found for product Id: {request.ChangeInventoryItemStatus.Id}.");
        }
    }
}
