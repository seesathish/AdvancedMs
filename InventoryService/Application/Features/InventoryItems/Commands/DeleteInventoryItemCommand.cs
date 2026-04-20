using MediatR;
using ResponseWrapperLib.Wrappers;

namespace Application.Features.InventoryItems.Commands
{
    public class DeleteInventoryItemCommand : IRequest<IResponseWrapper>
    {
        public int ItemId { get; set; }
    }

    public class DeleteInventoryItemCommandHandler : IRequestHandler<DeleteInventoryItemCommand, IResponseWrapper>
    {
        private readonly IInventoryItemService _service;

        public DeleteInventoryItemCommandHandler(IInventoryItemService service)
        {
            _service = service;
        }

        public async Task<IResponseWrapper> Handle(DeleteInventoryItemCommand request, CancellationToken cancellationToken)
        {
            var removedItemId = await _service.DeleteItemAsync(request.ItemId);
            if (removedItemId != 0)
            {
                return await ResponseWrapper.SuccessAsync(message: "Inventory Item Deleted successfully.");
            }
            return await ResponseWrapper.FailAsync(message: "Inventoty Item Does not exists.");
        }
    }
}
