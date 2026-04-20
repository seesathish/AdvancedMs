using Mapster;
using MediatR;
using ResponseWrapperLib.Models.Responses.Inventories;
using ResponseWrapperLib.Wrappers;

namespace Application.Features.InventoryItems.Queries
{
    public class GetInventoryItemsByProductIdQuery : IRequest<ResponseWrapper<List<InventoryItemResponse>>>
    {
        public int ProductId { get; set; }
    }

    public class GetInventoryItemsByProductIdQueryHandler :
        IRequestHandler<GetInventoryItemsByProductIdQuery, ResponseWrapper<List<InventoryItemResponse>>>
    {
        private readonly IInventoryItemService _inventoryItemService;

        public GetInventoryItemsByProductIdQueryHandler(IInventoryItemService inventoryItemService)
        {
            _inventoryItemService = inventoryItemService;
        }

        public async Task<ResponseWrapper<List<InventoryItemResponse>>> Handle(GetInventoryItemsByProductIdQuery request, CancellationToken cancellationToken)
        {
            var items = await _inventoryItemService.GetItemsByProductIdAsync(request.ProductId);
            if (items.Count > 0)
            {
                return await ResponseWrapper<List<InventoryItemResponse>>
                    .SuccessAsync(data: items.Adapt<List<InventoryItemResponse>>());
            }
            return await ResponseWrapper<List<InventoryItemResponse>>
                .FailAsync(message: $"No Inventory Items were found for product Id: {request.ProductId}");
        }
    }
}
