using ResponseWrapperLib.Models.Requests.Products;
using ResponseWrapperLib.Models.Responses.Products;
using ResponseWrapperLib.Wrappers;

namespace InventoryApp.Services.Interfaces
{
    public interface IProductService : IScoped
    {
        Task<IResponseWrapper<int>> CreateAsync(CreateProductRequest request);
        Task<IResponseWrapper<ProductResponse>> UpdateAsync(UpdateProductRequest request);
        Task<IResponseWrapper> DeleteAsync(int productId);
        Task<IResponseWrapper<List<ProductResponse>>> GetAllAsync();
        Task<IResponseWrapper<ProductResponse>> GetByIdAsync(int productId);
    }
}
