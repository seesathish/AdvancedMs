using Mapster;
using MediatR;
using ResponseWrapperLib.Models.Responses.Inventories;
using ResponseWrapperLib.Wrappers;

namespace Application.Features.InventoryItems.Queries
{
    public class GetInventoryItemByIdQuery : IRequest<ResponseWrapper<InventoryItemResponse>>
    {
        public int ItemId { get; set; }
    }

    public class GetInventoryItemByIdQueryHandler :
        IRequestHandler<GetInventoryItemByIdQuery, ResponseWrapper<InventoryItemResponse>>
    {
        private readonly IInventoryItemService _inventoryItemService;

        public GetInventoryItemByIdQueryHandler(IInventoryItemService inventoryItemService)
        {
            _inventoryItemService = inventoryItemService;
        }

        public async Task<ResponseWrapper<InventoryItemResponse>> Handle(GetInventoryItemByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _inventoryItemService.GetItemByIdAsync(request.ItemId);
            if (item.Id is not 0)
            {
                var mappedItem = item.Adapt<InventoryItemResponse>();

                var productResponse = await _inventoryItemService.GetProductByIdAsync(item.ProductId);

                if (productResponse.IsSuccessful)
                {
                    mappedItem.Product = productResponse.Data;

                    return await ResponseWrapper<InventoryItemResponse>.SuccessAsync(data: mappedItem);
                }
                return await ResponseWrapper<InventoryItemResponse>.SuccessAsync(data: mappedItem, messages: productResponse.Messages);
            }
            return await ResponseWrapper<InventoryItemResponse>.FailAsync(message: "Inventory Item does not exist.");
        }
    }
}
