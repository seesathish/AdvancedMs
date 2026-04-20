using ResponseWrapperLib.Models.Requests.Products;
using ResponseWrapperLib.Wrappers;

namespace InventoryApp.Services.Interfaces
{
    public interface IBrandService : IScoped
    {
        Task<IResponseWrapper> CreateAsync(CreateBrandRequest request);
        Task<IResponseWrapper> UpdateAsync(UpdateBrandRequest request);
    }
}
