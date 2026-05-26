using System.Security.Cryptography;
using System.Text;
using InventoryRequest.API.Domain.Entities;
using InventoryRequest.API.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace InventoryRequest.API.Infrastructure.Data;

public static class SeedData
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // Delete the database if it exists to clean up any half-migrated state
        await context.Database.EnsureDeletedAsync();
        // Recreate the database and tables from scratch
        await context.Database.EnsureCreatedAsync();

        if (!await context.Users.AnyAsync())
        {
            var users = new List<User>
            {
                new User
                {
                    Username = "employee",
                    PasswordHash = HashPassword("password123"),
                    FullName = "สมชาย ใจดี (Employee)",
                    Email = "somchai@scgp.com",
                    Role = Role.Employee,
                    Department = "Production Line A"
                },
                new User
                {
                    Username = "manager",
                    PasswordHash = HashPassword("password123"),
                    FullName = "สมศักดิ์ รักดี (Manager)",
                    Email = "somsak@scgp.com",
                    Role = Role.Manager,
                    Department = "Production Department"
                },
                new User
                {
                    Username = "storekeeper",
                    PasswordHash = HashPassword("password123"),
                    FullName = "วิชัย ร่วมใจ (Storekeeper)",
                    Email = "wichai@scgp.com",
                    Role = Role.Storekeeper,
                    Department = "Warehouse & Store"
                }
            };

            await context.Users.AddRangeAsync(users);
            await context.SaveChangesAsync();
        }

        if (!await context.InventoryItems.AnyAsync())
        {
            var items = new List<InventoryItem>
            {
                // PPE Group
                new InventoryItem
                {
                    Name = "หมวกนิรภัย SCG สีน้ำเงิน (Safety Helmet)",
                    Description = "หมวกนิรภัยมาตรฐานสากล สำหรับเจ้าหน้าที่ฝ่ายผลิตไลน์ A",
                    Category = ItemCategory.PPE,
                    StockQuantity = 50,
                    ReorderLevel = 10,
                    Unit = "ชิ้น",
                    UnitPrice = 350.00m
                },
                new InventoryItem
                {
                    Name = "แว่นตานิรภัยใส (Safety Goggles)",
                    Description = "แว่นตากันสะเก็ดและสารเคมี เลนส์เคลือบสารกันฝ้า",
                    Category = ItemCategory.PPE,
                    StockQuantity = 80,
                    ReorderLevel = 15,
                    Unit = "ชิ้น",
                    UnitPrice = 120.00m
                },
                new InventoryItem
                {
                    Name = "ถุงมือเคลือบยางกันบาด (Cut-Resistant Gloves)",
                    Description = "ถุงมือนิรภัยระดับ Level 5 สำหรับงานผลิตและซ่อมบำรุง",
                    Category = ItemCategory.PPE,
                    StockQuantity = 120,
                    ReorderLevel = 25,
                    Unit = "คู่",
                    UnitPrice = 85.00m
                },

                // Stationery Group
                new InventoryItem
                {
                    Name = "กระดาษ A4 Double A 80G",
                    Description = "กระดาษถ่ายเอกสารสีขาว สว่างหนา 80 แกรม บรรจุ 500 แผ่น/รีม",
                    Category = ItemCategory.Stationery,
                    StockQuantity = 200,
                    ReorderLevel = 30,
                    Unit = "รีม",
                    UnitPrice = 135.00m
                },
                new InventoryItem
                {
                    Name = "ปากกาเคมีตราม้า สีน้ำเงิน (Whiteboard Marker)",
                    Description = "ปากกาเขียนไวท์บอร์ด ลบออกได้ง่าย กลิ่นไม่ฉุน",
                    Category = ItemCategory.Stationery,
                    StockQuantity = 15, // Low Stock Alert
                    ReorderLevel = 20,
                    Unit = "ด้าม",
                    UnitPrice = 25.00m
                },

                // IT Equipment Group
                new InventoryItem
                {
                    Name = "เมาส์ไร้สาย Logitech (Wireless Mouse)",
                    Description = "เมาส์ไร้สาย USB สำหรับพนักงานออฟฟิศในโรงงาน",
                    Category = ItemCategory.ITEquipment,
                    StockQuantity = 25,
                    ReorderLevel = 5,
                    Unit = "ชิ้น",
                    UnitPrice = 490.00m
                },
                new InventoryItem
                {
                    Name = "คีย์บอร์ดสาย USB Dell",
                    Description = "คีย์บอร์ดแบบสาย แข็งแรงทนทาน ทนการกดใช้งานในออฟฟิศโรงงาน",
                    Category = ItemCategory.ITEquipment,
                    StockQuantity = 4, // ใกล้หมด
                    ReorderLevel = 5,
                    Unit = "ชิ้น",
                    UnitPrice = 390.00m
                },

                // Production Consumables
                new InventoryItem
                {
                    Name = "เทปกาวผ้าอุตสาหกรรม (Duct Tape)",
                    Description = "เทปกาวหน้ากว้าง 2 นิ้ว เหนียวพิเศษ ทนความร้อนสูง",
                    Category = ItemCategory.ProductionConsumables,
                    StockQuantity = 150,
                    ReorderLevel = 30,
                    Unit = "ม้วน",
                    UnitPrice = 90.00m
                },
                new InventoryItem
                {
                    Name = "สเปรย์หล่อลื่นเอนกประสงค์ WD-40 (400ml)",
                    Description = "สเปรย์ไล่ความชื้น หล่อลื่น ขจัดสนิม สำหรับเครื่องจักร",
                    Category = ItemCategory.ProductionConsumables,
                    StockQuantity = 60,
                    ReorderLevel = 12,
                    Unit = "กระป๋อง",
                    UnitPrice = 210.00m
                }
            };

            await context.InventoryItems.AddRangeAsync(items);
            await context.SaveChangesAsync();
        }
    }

    public static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        var builder = new StringBuilder();
        foreach (var b in bytes)
        {
            builder.Append(b.ToString("x2"));
        }
        return builder.ToString();
    }
}
