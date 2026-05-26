using InventoryRequest.API.Domain.Entities;
using InventoryRequest.API.Domain.Enums;
using InventoryRequest.API.Infrastructure.Data;
using InventoryRequest.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InventoryRequest.API.Services.Implementations;

public class InventoryService : IInventoryService
{
    private readonly AppDbContext _context;

    public InventoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<InventoryItem>> GetAllItemsAsync(ItemCategory? category = null)
    {
        IQueryable<InventoryItem> query = _context.InventoryItems;

        if (category.HasValue)
        {
            query = query.Where(i => i.Category == category.Value);
        }

        return await query.OrderBy(i => i.Name).ToListAsync();
    }

    public async Task<InventoryItem?> GetItemByIdAsync(int id)
    {
        return await _context.InventoryItems.FindAsync(id);
    }

    public async Task<InventoryItem> CreateItemAsync(InventoryItem item)
    {
        _context.InventoryItems.Add(item);
        await _context.SaveChangesAsync();
        return item;
    }

    public async Task<InventoryItem?> UpdateItemAsync(int id, InventoryItem item)
    {
        var existing = await _context.InventoryItems.FindAsync(id);
        if (existing == null) return null;

        existing.Name = item.Name;
        existing.Description = item.Description;
        existing.Category = item.Category;
        existing.StockQuantity = item.StockQuantity;
        existing.ReorderLevel = item.ReorderLevel;
        existing.Unit = item.Unit;
        existing.UnitPrice = item.UnitPrice;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> RestockItemAsync(int id, int quantity)
    {
        var existing = await _context.InventoryItems.FindAsync(id);
        if (existing == null || quantity <= 0) return false;

        existing.StockQuantity += quantity;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<InventoryItem>> GetLowStockItemsAsync()
    {
        return await _context.InventoryItems
            .Where(i => i.StockQuantity <= i.ReorderLevel)
            .OrderBy(i => i.StockQuantity)
            .ToListAsync();
    }
}
