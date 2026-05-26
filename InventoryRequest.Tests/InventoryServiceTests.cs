using InventoryRequest.API.Domain.Entities;
using InventoryRequest.API.Domain.Enums;
using InventoryRequest.API.Infrastructure.Data;
using InventoryRequest.API.Services.Implementations;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace InventoryRequest.Tests;

public class InventoryServiceTests
{
    private AppDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // ใช้ชื่อ DB แบบสุ่มเพื่อให้แต่ละ Test เคสทำงานแยกจากกัน
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task GetAllItemsAsync_ReturnsAllItemsOrderedByName()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        context.InventoryItems.AddRange(
            new InventoryItem { Name = "Beta Item", Category = ItemCategory.PPE, StockQuantity = 10, ReorderLevel = 5, UnitPrice = 10.0m },
            new InventoryItem { Name = "Alpha Item", Category = ItemCategory.PPE, StockQuantity = 20, ReorderLevel = 5, UnitPrice = 15.0m }
        );
        await context.SaveChangesAsync();

        var service = new InventoryService(context);

        // Act
        var result = await service.GetAllItemsAsync();

        // Assert
        var itemsList = result.ToList();
        Assert.Equal(2, itemsList.Count);
        Assert.Equal("Alpha Item", itemsList[0].Name); // ต้องเรียงลำดับตามตัวอักษร
        Assert.Equal("Beta Item", itemsList[1].Name);
    }

    [Fact]
    public async Task GetLowStockItemsAsync_ReturnsOnlyItemsBelowOrAtReorderLevel()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        context.InventoryItems.AddRange(
            new InventoryItem { Name = "Item Low Stock 1", StockQuantity = 4, ReorderLevel = 5 }, // Low stock
            new InventoryItem { Name = "Item Low Stock 2", StockQuantity = 5, ReorderLevel = 5 }, // Low stock (เท่ากับ ReorderLevel)
            new InventoryItem { Name = "Item Normal Stock", StockQuantity = 10, ReorderLevel = 5 } // Normal
        );
        await context.SaveChangesAsync();

        var service = new InventoryService(context);

        // Act
        var result = await service.GetLowStockItemsAsync();

        // Assert
        var lowStockList = result.ToList();
        Assert.Equal(2, lowStockList.Count);
        Assert.Contains(lowStockList, i => i.Name == "Item Low Stock 1");
        Assert.Contains(lowStockList, i => i.Name == "Item Low Stock 2");
        Assert.DoesNotContain(lowStockList, i => i.Name == "Item Normal Stock");
    }

    [Fact]
    public async Task RestockItemAsync_IncrementsStockQuantity()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var item = new InventoryItem { Name = "Item to Restock", StockQuantity = 10, ReorderLevel = 5 };
        context.InventoryItems.Add(item);
        await context.SaveChangesAsync();

        var service = new InventoryService(context);

        // Act
        var success = await service.RestockItemAsync(item.Id, 15);
        var updatedItem = await context.InventoryItems.FindAsync(item.Id);

        // Assert
        Assert.True(success);
        Assert.NotNull(updatedItem);
        Assert.Equal(25, updatedItem.StockQuantity); // 10 + 15 = 25
    }
}
