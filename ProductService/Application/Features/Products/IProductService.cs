using Domain;

namespace Application.Features.Products
{
    public interface IProductService
    {
        Task<int> CreateAsync(Product newProduct);
        Task<Product> UpdateAsync(Product updateProduct);
        Task<int> DeleteAsync(int id);
        Task<Product> GetByIdAsync(int id);
        Task<List<Product>> GetAllAsync();
        Task<bool> DoesExistAsync(int id);
    }
}
