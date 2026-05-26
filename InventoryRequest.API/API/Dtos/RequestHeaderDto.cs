using InventoryRequest.API.Domain.Enums;

namespace InventoryRequest.API.API.Dtos;

public class RequestHeaderDto
{
    public int Id { get; set; }
    public string RequestNumber { get; set; } = string.Empty;
    
    public int RequesterId { get; set; }
    public string RequesterName { get; set; } = string.Empty;
    public string RequesterDepartment { get; set; } = string.Empty;
    
    public DateTime RequestDate { get; set; }
    
    public int? ApproverId { get; set; }
    public string? ApproverName { get; set; }
    public DateTime? ActionDate { get; set; }
    
    public RequestStatus Status { get; set; }
    public string? Remarks { get; set; }
    
    public List<RequestDetailDto> Details { get; set; } = new();
}

public class RequestDetailDto
{
    public int Id { get; set; }
    public int InventoryItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string ItemCategory { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public int RequestedQuantity { get; set; }
    public int ApprovedQuantity { get; set; }
    public decimal UnitPrice { get; set; }
}
