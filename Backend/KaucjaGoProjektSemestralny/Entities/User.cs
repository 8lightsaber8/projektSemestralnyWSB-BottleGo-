using KaucjaGoProjektSemestralny.Enums;
namespace KaucjaGoProjektSemestralny.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string? PhoneNumber { get; set; }
    public UserRole Role { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<Order> ClientOrders { get; set; } = new List<Order>();
    public ICollection<Order> CourierOrders { get; set; } = new List<Order>();
    public ICollection<LedgerEntry> LedgerEntries { get; set; } = new List<LedgerEntry>();
}