namespace InventoryRequest.API.API.Dtos;

public class CreateRequestDto
{
    public int RequesterId { get; set; }
    public string? Remarks { get; set; }
    public List<CreateRequestItemDto> Items { get; set; } = new();
}

public class CreateRequestItemDto
{
    public int InventoryItemId { get; set; }
    public int Quantity { get; set; }
}
