using Application.Features.Products;
using Domain;
using Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(Product newProduct)
        {
            await _context.Products.AddAsync(newProduct);
            await _context.SaveChangesAsync();
            return newProduct.Id;
        }

        public async Task<int> DeleteAsync(int id)
        {
            var productInDb = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (productInDb != null)
            {
                _context.Products.Remove(productInDb);
                await _context.SaveChangesAsync();
                return productInDb.Id;
            }
            return 0;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            var products = await _context.Products
                .ToListAsync();
            return products;
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            var productInDb = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (productInDb is not null)
            {
                return productInDb;
            }
            return new();
        }

        public async Task<Product> UpdateAsync(Product updateProduct)
        {
            _context.Products.Update(updateProduct);
            await _context.SaveChangesAsync();

            return updateProduct;
        }

        public async Task<bool> DoesExistAsync(int id)
        {
            return await _context.Products.AnyAsync(p => p.Id == id);
        }
    }
}
