using InventoryRequest.API.Domain.Enums;

namespace InventoryRequest.API.Domain.Entities;

public class InventoryItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ItemCategory Category { get; set; }
    public int StockQuantity { get; set; }
    public int ReorderLevel { get; set; } // เมื่อต่ำกว่าหรือเท่ากับค่านี้ระบบจะแจ้งเตือน (Low stock)
    public string Unit { get; set; } = "Pcs"; // หน่วยนับ เช่น ชิ้น, กล่อง, คู่
    public decimal UnitPrice { get; set; }
}
