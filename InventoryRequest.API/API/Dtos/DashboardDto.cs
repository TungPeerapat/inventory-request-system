namespace InventoryRequest.API.API.Dtos;

public class DashboardDto
{
    public int PendingCount { get; set; }
    public int ApprovedCount { get; set; }
    public int RejectedCount { get; set; }
    public int DispatchedCount { get; set; }
    public int LowStockItemsCount { get; set; }
    
    // สรุปยอดเบิกตามประเภทสินค้า สำหรับสร้างกราฟ
    public Dictionary<string, int> CategoryDistribution { get; set; } = new();
}
