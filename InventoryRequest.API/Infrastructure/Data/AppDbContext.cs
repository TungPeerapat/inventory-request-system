using Microsoft.EntityFrameworkCore;
using InventoryRequest.API.Domain.Entities;

namespace InventoryRequest.API.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<RequestHeader> RequestHeaders => Set<RequestHeader>();
    public DbSet<RequestDetail> RequestDetails => Set<RequestDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // กำหนดความสัมพันธ์ระว่าง RequestHeader กับ User (Requester และ Approver)
        modelBuilder.Entity<RequestHeader>()
            .HasOne(r => r.Requester)
            .WithMany()
            .HasForeignKey(r => r.RequesterId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RequestHeader>()
            .HasOne(r => r.Approver)
            .WithMany()
            .HasForeignKey(r => r.ApproverId)
            .OnDelete(DeleteBehavior.Restrict);

        // กำหนดโครงสร้างคีย์และความสัมพันธ์อื่นๆ
        modelBuilder.Entity<RequestDetail>()
            .HasOne(d => d.InventoryItem)
            .WithMany()
            .HasForeignKey(d => d.InventoryItemId)
            .OnDelete(DeleteBehavior.Restrict);

        // กำหนด Decimal Precision สำหรับราคาต่อหน่วย
        modelBuilder.Entity<InventoryItem>()
            .Property(i => i.UnitPrice)
            .HasPrecision(18, 2);
    }
}
