using InventoryRequest.API.Domain.Entities;
using InventoryRequest.API.Domain.Enums;

namespace InventoryRequest.API.Services.Interfaces;

public interface IInventoryService
{
    Task<IEnumerable<InventoryItem>> GetAllItemsAsync(ItemCategory? category = null);
    Task<InventoryItem?> GetItemByIdAsync(int id);
    Task<InventoryItem> CreateItemAsync(InventoryItem item);
    Task<InventoryItem?> UpdateItemAsync(int id, InventoryItem item);
    Task<bool> RestockItemAsync(int id, int quantity);
    Task<IEnumerable<InventoryItem>> GetLowStockItemsAsync();
}
