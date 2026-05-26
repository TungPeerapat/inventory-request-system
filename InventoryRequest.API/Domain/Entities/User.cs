using InventoryRequest.API.Domain.Enums;

namespace InventoryRequest.API.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty; // เก็บแบบ hash เพื่อความปลอดภัย
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Role Role { get; set; }
    public string Department { get; set; } = string.Empty; // เช่น Production, IT, Accounting, Warehouse
}
