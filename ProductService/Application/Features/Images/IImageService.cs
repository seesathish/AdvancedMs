using Domain;

namespace Application.Features.Images
{
    public interface IImageService
    {
        Task<int> CreateAsync(Image newImage);
        Task<int> DeleteAsync(int id);
        Task<Image> GetByIdAsync(int id);
        Task<List<Image>> GetByProductIdAsync(int productId);
    }
}
