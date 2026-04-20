using ResponseWrapperLib.Models.Requests.Inventories;
using ResponseWrapperLib.Models.Responses.Inventories;
using ResponseWrapperLib.Wrappers;

namespace InventoryApp.Services.Interfaces
{
    public interface IInventoryService : IScoped
    {
        Task<IResponseWrapper> UpdateAsync(ChangeInventoryItemStatusRequest request);
        Task<IResponseWrapper> DeleteAsync(int id);
        Task<IResponseWrapper<List<InventoryItemResponse>>> GetAllAsync();
        Task<IResponseWrapper<List<InventoryItemResponse>>> GetItemsByProductIdAsync(int productId);
        Task<IResponseWrapper<InventoryItemResponse>> GetByIdAsync(int id);
    }
}
