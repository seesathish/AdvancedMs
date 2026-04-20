using Application.Features.Images;
using Domain;
using Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class ImageService : IImageService
    {
        private readonly ApplicationDbContext _context;

        public ImageService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(Image newImage)
        {
            await _context.Images.AddAsync(newImage);
            await _context.SaveChangesAsync();
            return newImage.Id;
        }

        public async Task<int> DeleteAsync(int id)
        {
            var imageInDb = await _context.Images.FirstAsync(i => i.Id == id);
            _context.Images.Remove(imageInDb);
            await _context.SaveChangesAsync();

            return imageInDb.Id;
        }

        public async Task<Image> GetByIdAsync(int id)
        {
            var imageInDb = await _context.Images.FirstOrDefaultAsync(i => i.Id == id);
            if (imageInDb is not null)
            {
                return imageInDb;
            }
            return new();
        }

        public async Task<List<Image>> GetByProductIdAsync(int productId)
        {
            var images = await _context.Images
                .Where(i => i.ProductId == productId)
                .ToListAsync();
            if (images.Count > 0)
            {
                return images;
            }
            return [];
        }
    }
}
