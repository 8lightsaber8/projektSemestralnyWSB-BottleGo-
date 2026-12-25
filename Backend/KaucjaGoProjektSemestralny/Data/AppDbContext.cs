using Microsoft.EntityFrameworkCore;
using KaucjaGoProjektSemestralny.Entities;
namespace KaucjaGoProjektSemestralny.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<LedgerEntry> LedgerEntries { get; set; }
    public DbSet<Tariff> Tariffs { get; set; }
    public AppDbContext(DbContextOptions<AppDbContext> options) :  base(options) {}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tariff>().HasData(
            new Tariff
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Code = "BASIC",
                Name = "Basic",
                MonthlyFee = 0.00m,
                PickupFee = 12.99m,
                MinimumItems = 50
            },
            new Tariff
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Code = "PLUS",
                Name = "Plus",
                MonthlyFee = 19.99m,
                PickupFee = 7.99m,
                MinimumItems = 20
            });
        modelBuilder.Entity<Order>()
            .HasOne(o => o.Client)
            .WithMany(u => u.ClientOrders)
            .HasForeignKey(o => o.ClientId);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.Courier)
            .WithMany(u => u.CourierOrders)
            .HasForeignKey(o => o.CourierId);

        modelBuilder.Entity<OrderItem>()
            .HasOne(o => o.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(o => o.OrderId);

        modelBuilder.Entity<LedgerEntry>()
            .HasOne(o => o.Order)
            .WithMany(o => o.LedgerEntries)
            .HasForeignKey(o => o.OrderId);

        modelBuilder.Entity<LedgerEntry>()
            .HasOne(o => o.User)
            .WithMany(u => u.LedgerEntries)
            .HasForeignKey(o => o.UserId);
        modelBuilder.Entity<Order>()
            .HasOne(o => o.Tariff)
            .WithMany(t => t.Orders)
            .HasForeignKey(o => o.TariffId)
            .IsRequired();
        modelBuilder.Entity<Tariff>()
            .HasIndex(t => t.Code)
            .IsUnique();
        base.OnModelCreating(modelBuilder);
    }
}
