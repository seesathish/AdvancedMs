using Application.Features.InventoryItems;
using Domain;
using Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using ResponseWrapperLib.Models.Responses.Products;
using ResponseWrapperLib.Wrappers;

namespace Infrastructure.Services
{
    public class InventoryItemService : IInventoryItemService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        public InventoryItemService(ApplicationDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        public async Task ChangeItemStatusAsync(List<InventoryItem> statusChangedItems)
        {
            _context.InventoryItems.UpdateRange(statusChangedItems);
            await _context.SaveChangesAsync();
        }

        public async Task CreateItemsAsync(List<InventoryItem> newItems)
        {
            await _context.InventoryItems.AddRangeAsync(newItems);
            await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteItemAsync(int id)
        {
            var inventoryItem = await _context.InventoryItems.FirstOrDefaultAsync(item => item.Id == id);
            if (inventoryItem != null)
            {
                _context.InventoryItems.Remove(inventoryItem);
                await _context.SaveChangesAsync();
                return inventoryItem.Id;
            }
            return 0;
        }

        public async Task<InventoryItem> GetItemByIdAsync(int id)
        {
            var inventoryItem = await _context.InventoryItems.FirstOrDefaultAsync(item => item.Id == id);
            if (inventoryItem is not null)
            {
                return inventoryItem;
            }
            return new();
        }

        public async Task<List<InventoryItem>> GetItemsAsync()
        {
            var inventoryItems = await _context.InventoryItems.ToListAsync();
            if (inventoryItems.Count > 0)
            {
                return inventoryItems;
            }
            return [];
        }

        public async Task<List<InventoryItem>> GetItemsByProductIdAsync(int productId)
        {
            var invetoryItems = await _context.InventoryItems
                .Where(item => item.ProductId == productId)
                .ToListAsync();

            if (invetoryItems.Count > 0)
            {
                return invetoryItems;
            }
            return [];
        }

        public async Task<ResponseWrapper<ProductResponse>> GetProductByIdAsync(int productId)
        {
            var client = _httpClientFactory.CreateClient("ProductServiceClient");

            var response = await client.GetAsync($"product/products/{productId}");

            return await response.ToResponse<ProductResponse>();
        }
    }
}
