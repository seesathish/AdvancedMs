using MediatR;
using ResponseWrapperLib.Models.Requests.Inventories;
using ResponseWrapperLib.Wrappers;

namespace Application.Features.InventoryItems.Commands
{
    public class ChangeInventoryItemStatusCommand : IRequest<IResponseWrapper>
    {
        public ChangeInventoryItemStatusRequest ChangeInventoryItemStatus { get; set; }
    }

    public class ChangeInventoryItemStatusCommandHandler : IRequestHandler<ChangeInventoryItemStatusCommand, IResponseWrapper>
    {
        private readonly IInventoryItemService _inventoryItemService;

        public ChangeInventoryItemStatusCommandHandler(IInventoryItemService inventoryItemService)
        {
            _inventoryItemService = inventoryItemService;
        }

        public async Task<IResponseWrapper> Handle(ChangeInventoryItemStatusCommand request, CancellationToken cancellationToken)
        {
            var item = await _inventoryItemService.GetItemByIdAsync(request.ChangeInventoryItemStatus.Id);
            if (item.Id is not 0)
            {
                item.Status = request.ChangeInventoryItemStatus.Status;
                await _inventoryItemService.ChangeItemStatusAsync([item]);
                return await ResponseWrapper.SuccessAsync(message: $"Inventory Item Status change to '{item.Status}'");
            }
            return await ResponseWrapper
                .FailAsync(message: $"No Inventory Item was found for Id: {request.ChangeInventoryItemStatus.Id}.");
        }
    }
}
