using Domain;
using ResponseWrapperLib.Models.Responses.Products;
using ResponseWrapperLib.Wrappers;

namespace Application.Features.InventoryItems
{
    public interface IInventoryItemService
    {
        Task CreateItemsAsync(List<InventoryItem> newItems);
        Task<InventoryItem> GetItemByIdAsync(int id);
        Task<List<InventoryItem>> GetItemsByProductIdAsync(int productId);
        Task<List<InventoryItem>> GetItemsAsync();
        Task ChangeItemStatusAsync(List<InventoryItem> statusChangedItems);
        Task<int> DeleteItemAsync(int id);
        Task<ResponseWrapper<ProductResponse>> GetProductByIdAsync(int productId);
    }
}
