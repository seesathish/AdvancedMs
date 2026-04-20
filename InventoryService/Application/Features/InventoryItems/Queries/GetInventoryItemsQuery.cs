using Mapster;
using MediatR;
using ResponseWrapperLib.Models.Responses.Inventories;
using ResponseWrapperLib.Wrappers;

namespace Application.Features.InventoryItems.Queries
{
    public class GetInventoryItemsQuery : IRequest<ResponseWrapper<List<InventoryItemResponse>>>
    {
    }

    public class GetInventoryItemsQueryHandler : 
        IRequestHandler<GetInventoryItemsQuery, ResponseWrapper<List<InventoryItemResponse>>>
    {
        private readonly IInventoryItemService _inventoryItemService;

        public GetInventoryItemsQueryHandler(IInventoryItemService inventoryItemService)
        {
            _inventoryItemService = inventoryItemService;
        }

        public async Task<ResponseWrapper<List<InventoryItemResponse>>> Handle(GetInventoryItemsQuery request, CancellationToken cancellationToken)
        {
            var items = await _inventoryItemService.GetItemsAsync();
            if (items.Count > 0)
            {
                return await ResponseWrapper<List<InventoryItemResponse>>
                    .SuccessAsync(data: items.Adapt<List<InventoryItemResponse>>());
            }
            return await ResponseWrapper<List<InventoryItemResponse>>.FailAsync(message: "No Inventory Items were found");
        }
    }
}
