using Application.Features.Brands;
using Domain;
using Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class BrandService : IBrandService
    {
        #region Complete Implementation
        private readonly ApplicationDbContext _context;

        public BrandService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(Brand newBrand)
        {
            await _context.Brands.AddAsync(newBrand);
            await _context.SaveChangesAsync();
            return newBrand.Id;
        }

        public async Task<int> DeleteAsync(int id)
        {
            var brandInDb = await _context.Brands.FirstAsync(b => b.Id == id);
            _context.Brands.Remove(brandInDb);
            await _context.SaveChangesAsync();
            return id;
        }

        public async Task<List<Brand>> GetAllAsync()
        {
            var brands = await _context.Brands.ToListAsync();
            if (brands.Count > 0)
            {
                return brands;
            }
            return [];
        }

        public async Task<Brand> GetByIdAsync(int id)
        {
            var brandInDb = await _context.Brands.FirstOrDefaultAsync(b => b.Id == id);
            if (brandInDb is not null)
            {
                return brandInDb;
            }
            return new Brand();
        }

        public async Task<Brand> UpdateAsync(Brand updateBrand)
        {
            _context.Brands.Update(updateBrand);
            await _context.SaveChangesAsync();
            return updateBrand;
        }

        public async Task<bool> DoesExistAsync(int id)
        {
            return await _context.Brands.AnyAsync(b => b.Id == id);
        }
        #endregion
    }
}
