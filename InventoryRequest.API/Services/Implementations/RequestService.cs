using InventoryRequest.API.API.Dtos;
using InventoryRequest.API.Domain.Entities;
using InventoryRequest.API.Domain.Enums;
using InventoryRequest.API.Infrastructure.Data;
using InventoryRequest.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InventoryRequest.API.Services.Implementations;

public class RequestService : IRequestService
{
    private readonly AppDbContext _context;

    public RequestService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<RequestHeaderDto> CreateRequestAsync(CreateRequestDto dto)
    {
        // 1. สร้าง Request Number แบบรันนิ่งอัตโนมัติ: REQ-yyyyMMdd-XXXX
        var todayStr = DateTime.UtcNow.ToString("yyyyMMdd");
        var prefix = $"REQ-{todayStr}-";
        
        // ใช้ LINQ ค้นหาจำนวนใบเบิกของวันนี้ เพื่อหาเลขถัดไป
        var todayCount = await _context.RequestHeaders
            .CountAsync(r => r.RequestNumber.StartsWith(prefix));
        
        var requestNumber = $"{prefix}{(todayCount + 1).ToString("D4")}";

        // 2. สร้าง Entity RequestHeader
        var header = new RequestHeader
        {
            RequestNumber = requestNumber,
            RequesterId = dto.RequesterId,
            RequestDate = DateTime.UtcNow,
            Status = RequestStatus.PendingApproval,
            Remarks = dto.Remarks
        };

        // 3. เพิ่มรายการย่อย (Details)
        foreach (var itemDto in dto.Items)
        {
            var item = await _context.InventoryItems.FindAsync(itemDto.InventoryItemId);
            if (item == null)
            {
                throw new KeyNotFoundException($"ไม่พบสินค้าไอดี {itemDto.InventoryItemId} ในระบบ");
            }

            header.RequestDetails.Add(new RequestDetail
            {
                InventoryItemId = itemDto.InventoryItemId,
                RequestedQuantity = itemDto.Quantity,
                ApprovedQuantity = itemDto.Quantity // ค่าตั้งต้นคืออนุมัติตามที่ขอ
            });
        }

        _context.RequestHeaders.Add(header);
        await _context.SaveChangesAsync();

        // ดึงข้อมูลอีกครั้งแบบ Full Details เพื่อส่งกลับเป็น DTO
        return await GetRequestByIdAsync(header.Id) 
            ?? throw new InvalidOperationException("เกิดข้อผิดพลาดในการโหลดข้อมูลใบเบิกที่เพิ่งสร้าง");
    }

    public async Task<IEnumerable<RequestHeaderDto>> GetRequestsAsync(RequestStatus? status = null, int? requesterId = null)
    {
        IQueryable<RequestHeader> query = _context.RequestHeaders
            .Include(r => r.Requester)
            .Include(r => r.Approver)
            .Include(r => r.RequestDetails)
                .ThenInclude(d => d.InventoryItem);

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        if (requesterId.HasValue)
        {
            query = query.Where(r => r.RequesterId == requesterId.Value);
        }

        // หลีกเลี่ยง Circular Reference และ Over-fetching
        return await query
            .OrderByDescending(r => r.RequestDate)
            .Select(r => MapToDto(r))
            .ToListAsync();
    }

    public async Task<RequestHeaderDto?> GetRequestByIdAsync(int id)
    {
        var header = await _context.RequestHeaders
            .Include(r => r.Requester)
            .Include(r => r.Approver)
            .Include(r => r.RequestDetails)
                .ThenInclude(d => d.InventoryItem)
            .FirstOrDefaultAsync(r => r.Id == id);

        return header != null ? MapToDto(header) : null;
    }

    public async Task<bool> ApproveRequestAsync(int requestId, int approverId, string? remarks = null)
    {
        var request = await _context.RequestHeaders.FindAsync(requestId);
        if (request == null || request.Status != RequestStatus.PendingApproval)
            return false;

        request.Status = RequestStatus.Approved;
        request.ApproverId = approverId;
        request.ActionDate = DateTime.UtcNow;
        if (!string.IsNullOrEmpty(remarks))
        {
            request.Remarks = remarks;
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RejectRequestAsync(int requestId, int approverId, string? remarks = null)
    {
        var request = await _context.RequestHeaders.FindAsync(requestId);
        if (request == null || request.Status != RequestStatus.PendingApproval)
            return false;

        request.Status = RequestStatus.Rejected;
        request.ApproverId = approverId;
        request.ActionDate = DateTime.UtcNow;
        request.Remarks = remarks ?? "Rejected by manager";

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DispatchRequestAsync(int requestId, int storekeeperId, List<RequestDetailDto>? customQuantities = null)
    {
        //Transaction
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var request = await _context.RequestHeaders
                .Include(r => r.RequestDetails)
                    .ThenInclude(d => d.InventoryItem)
                .FirstOrDefaultAsync(r => r.Id == requestId);

            if (request == null || request.Status != RequestStatus.Approved)
            {
                return false;
            }

            // อัปเดตปริมาณสินค้าที่จ่ายจริง (ถ้าสโตร์ปรับเปลี่ยนแก้ไข)
            if (customQuantities != null)
            {
                foreach (var cq in customQuantities)
                {
                    var detail = request.RequestDetails.FirstOrDefault(d => d.Id == cq.Id);
                    if (detail != null)
                    {
                        detail.ApprovedQuantity = cq.ApprovedQuantity;
                    }
                }
            }

            // ตัดสต็อกสินค้าจริง
            foreach (var detail in request.RequestDetails)
            {
                var item = detail.InventoryItem;
                if (item.StockQuantity < detail.ApprovedQuantity)
                {
                    throw new InvalidOperationException($"สินค้า '{item.Name}' มีสต็อกไม่เพียงพอ (คงเหลือ: {item.StockQuantity}, จ่ายจริง: {detail.ApprovedQuantity})");
                }

                item.StockQuantity -= detail.ApprovedQuantity;
            }

            request.Status = RequestStatus.Dispatched;
            request.ApproverId = storekeeperId; // บันทึกว่าสโตร์คนไหนเป็นคนจ่ายของ
            request.ActionDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return true;
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<DashboardDto> GetDashboardStatsAsync()
    {
        // 1. ดึงสถิติจำนวนใบเบิกแยกตามสถานะ
        var statsQuery = await _context.RequestHeaders
            .GroupBy(r => r.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        // 2. ดึงสินค้าใกล้หมด
        var lowStockCount = await _context.InventoryItems
            .CountAsync(i => i.StockQuantity <= i.ReorderLevel);

        var dto = new DashboardDto
        {
            PendingCount = statsQuery.FirstOrDefault(s => s.Status == RequestStatus.PendingApproval)?.Count ?? 0,
            ApprovedCount = statsQuery.FirstOrDefault(s => s.Status == RequestStatus.Approved)?.Count ?? 0,
            RejectedCount = statsQuery.FirstOrDefault(s => s.Status == RequestStatus.Rejected)?.Count ?? 0,
            DispatchedCount = statsQuery.FirstOrDefault(s => s.Status == RequestStatus.Dispatched)?.Count ?? 0,
            LowStockItemsCount = lowStockCount
        };

        // 3. หายอดความนิยมเบิกสินค้าแยกตามหมวดหมู่ (Category Distribution)
        var categoryQuery = await _context.RequestDetails
            .Include(d => d.InventoryItem)
            .GroupBy(d => d.InventoryItem.Category)
            .Select(g => new { Category = g.Key, TotalQty = g.Sum(d => d.RequestedQuantity) })
            .ToListAsync();

        foreach (var c in categoryQuery)
        {
            dto.CategoryDistribution[c.Category.ToString()] = c.TotalQty;
        }

        return dto;
    }

    // Helper method สำหรับแปลง Entity เป็น DTO
    private static RequestHeaderDto MapToDto(RequestHeader r)
    {
        return new RequestHeaderDto
        {
            Id = r.Id,
            RequestNumber = r.RequestNumber,
            RequesterId = r.RequesterId,
            RequesterName = r.Requester?.FullName ?? "Unknown",
            RequesterDepartment = r.Requester?.Department ?? "Unknown",
            RequestDate = r.RequestDate,
            ApproverId = r.ApproverId,
            ApproverName = r.Approver?.FullName,
            ActionDate = r.ActionDate,
            Status = r.Status,
            Remarks = r.Remarks,
            Details = r.RequestDetails.Select(d => new RequestDetailDto
            {
                Id = d.Id,
                InventoryItemId = d.InventoryItemId,
                ItemName = d.InventoryItem?.Name ?? "Unknown Item",
                ItemCategory = d.InventoryItem?.Category.ToString() ?? "Unknown",
                Unit = d.InventoryItem?.Unit ?? "Pcs",
                RequestedQuantity = d.RequestedQuantity,
                ApprovedQuantity = d.ApprovedQuantity,
                UnitPrice = d.InventoryItem?.UnitPrice ?? 0
            }).ToList()
        };
    }
}
