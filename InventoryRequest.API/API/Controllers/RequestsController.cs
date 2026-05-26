using InventoryRequest.API.API.Dtos;
using InventoryRequest.API.Domain.Enums;
using InventoryRequest.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InventoryRequest.API.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RequestsController : ControllerBase
{
    private readonly IRequestService _requestService;

    public RequestsController(IRequestService requestService)
    {
        _requestService = requestService;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] RequestStatus? status, [FromQuery] int? requesterId)
    {
        var requests = await _requestService.GetRequestsAsync(status, requesterId);
        return Ok(requests);
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var stats = await _requestService.GetDashboardStatsAsync();
        return Ok(stats);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var request = await _requestService.GetRequestByIdAsync(id);
        if (request == null) return NotFound(new { message = $"ไม่พบใบเบิกไอดี {id}" });
        return Ok(request);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRequestDto dto)
    {
        try
        {
            var created = await _requestService.CreateRequestAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (KeyNotFoundException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "เกิดข้อผิดพลาดในการสร้างใบเบิก", details = ex.Message });
        }
    }

    [HttpPost("{id}/approve")]
    public async Task<IActionResult> Approve(int id, [FromBody] ActionDto dto)
    {
        var success = await _requestService.ApproveRequestAsync(id, dto.UserId, dto.Remarks);
        if (!success) return BadRequest(new { message = "ไม่สามารถอนุมัติใบเบิกนี้ได้ (อาจไม่ใช่สถานะรออนุมัติหรือใบเบิกไม่มีอยู่จริง)" });
        return Ok(new { message = "อนุมัติใบเบิกสำเร็จ" });
    }

    [HttpPost("{id}/reject")]
    public async Task<IActionResult> Reject(int id, [FromBody] ActionDto dto)
    {
        var success = await _requestService.RejectRequestAsync(id, dto.UserId, dto.Remarks);
        if (!success) return BadRequest(new { message = "ไม่สามารถปฏิเสธใบเบิกนี้ได้ (อาจไม่ใช่สถานะรออนุมัติหรือใบเบิกไม่มีอยู่จริง)" });
        return Ok(new { message = "ปฏิเสธใบเบิกสำเร็จ" });
    }

    [HttpPost("{id}/dispatch")]
    public async Task<IActionResult> Dispatch(int id, [FromBody] DispatchActionDto dto)
    {
        try
        {
            var success = await _requestService.DispatchRequestAsync(id, dto.StorekeeperId, dto.Details);
            if (!success) return BadRequest(new { message = "ไม่สามารถจ่ายของสำหรับใบเบิกนี้ได้ (อาจยังไม่ผ่านการอนุมัติ)" });
            return Ok(new { message = "จ่ายสินค้าเรียบร้อยและปรับสต็อกสำเร็จ" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "เกิดข้อผิดพลาดในการจ่ายสินค้า", details = ex.Message });
        }
    }
}

public class ActionDto
{
    public int UserId { get; set; }
    public string? Remarks { get; set; }
}

public class DispatchActionDto
{
    public int StorekeeperId { get; set; }
    public List<RequestDetailDto>? Details { get; set; }
}
