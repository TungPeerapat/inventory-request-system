namespace InventoryRequest.API.Domain.Enums;

public enum RequestStatus
{
    PendingApproval, // รออนุมัติจาก Manager
    Approved,        // อนุมัติแล้ว รอสโตร์จ่ายของ
    Rejected,        // ปฏิเสธคำขอ
    Dispatched       // จ่ายของเรียบร้อยแล้ว (เสร็จสิ้น)
}
