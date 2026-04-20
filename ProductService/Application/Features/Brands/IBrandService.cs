using Domain;

namespace Application.Features.Brands
{
    public interface IBrandService
    {
        Task<int> CreateAsync(Brand newBrand);
        Task<Brand> UpdateAsync(Brand updateBrand);
        Task<int> DeleteAsync(int id);
        Task<Brand> GetByIdAsync(int id);
        Task<List<Brand>> GetAllAsync();
        Task<bool> DoesExistAsync(int id);
    }
}
