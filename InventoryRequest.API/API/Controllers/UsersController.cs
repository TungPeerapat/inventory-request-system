using InventoryRequest.API.API.Dtos;
using InventoryRequest.API.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryRequest.API.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var passwordHash = SeedData.HashPassword(dto.Password);
        
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username.ToLower() == dto.Username.ToLower() && u.PasswordHash == passwordHash);

        if (user == null)
        {
            return Unauthorized(new { message = "ชื่อผู้ใช้งานหรือรหัสผ่านไม่ถูกต้อง" });
        }

        return Ok(new
        {
            user.Id,
            user.Username,
            user.FullName,
            user.Email,
            Role = user.Role.ToString(),
            user.Department
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _context.Users
            .Select(u => new
            {
                u.Id,
                u.Username,
                u.FullName,
                Role = u.Role.ToString(),
                u.Department
            })
            .ToListAsync();

        return Ok(users);
    }
}
