namespace InventoryRequest.API.Domain.Entities;

public class RequestDetail
{
    public int Id { get; set; }
    public int RequestHeaderId { get; set; }
    
    public int InventoryItemId { get; set; }
    public InventoryItem InventoryItem { get; set; } = null!;
    
    public int RequestedQuantity { get; set; }
    public int ApprovedQuantity { get; set; } // จำนวนที่สโตร์จ่ายจริง (อาจน้อยกว่าหรือเท่ากับที่เบิก)
}
