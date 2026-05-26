using InventoryRequest.API.Domain.Entities;
using InventoryRequest.API.Domain.Enums;
using InventoryRequest.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InventoryRequest.API.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoryController(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] ItemCategory? category)
    {
        var items = await _inventoryService.GetAllItemsAsync(category);
        return Ok(items);
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock()
    {
        var items = await _inventoryService.GetLowStockItemsAsync();
        return Ok(items);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _inventoryService.GetItemByIdAsync(id);
        if (item == null) return NotFound(new { message = $"ไม่พบสินค้าไอดี {id}" });
        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] InventoryItem item)
    {
        var created = await _inventoryService.CreateItemAsync(item);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] InventoryItem item)
    {
        var updated = await _inventoryService.UpdateItemAsync(id, item);
        if (updated == null) return NotFound(new { message = $"ไม่พบสินค้าไอดี {id}" });
        return Ok(updated);
    }

    [HttpPost("{id}/restock")]
    public async Task<IActionResult> Restock(int id, [FromBody] RestockDto dto)
    {
        var success = await _inventoryService.RestockItemAsync(id, dto.Quantity);
        if (!success) return BadRequest(new { message = "ไม่สามารถเติมสต็อกสินค้าได้ ตรวจสอบไอดีและจำนวนสินค้า" });
        return Ok(new { message = "เติมสต็อกสินค้าสำเร็จ" });
    }
}

public class RestockDto
{
    public int Quantity { get; set; }
}
