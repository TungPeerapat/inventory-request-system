using InventoryRequest.API.Domain.Enums;

namespace InventoryRequest.API.Domain.Entities;

public class RequestHeader
{
    public int Id { get; set; }
    public string RequestNumber { get; set; } = string.Empty; // Format: REQ-yyyyMMdd-XXXX
    public int RequesterId { get; set; }
    public User Requester { get; set; } = null!;
    public DateTime RequestDate { get; set; } = DateTime.UtcNow;
    
    public int? ApproverId { get; set; }
    public User? Approver { get; set; }
    public DateTime? ActionDate { get; set; } // วันที่อนุมัติหรือปฏิเสธ
    
    public RequestStatus Status { get; set; } = RequestStatus.PendingApproval;
    public string? Remarks { get; set; } // คำอธิบายหรือเหตุผลในการเบิก/ปฏิเสธ
    
    public ICollection<RequestDetail> RequestDetails { get; set; } = new List<RequestDetail>();
}
