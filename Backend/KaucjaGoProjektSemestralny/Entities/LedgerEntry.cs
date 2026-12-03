using KaucjaGoProjektSemestralny.Enums;

namespace KaucjaGoProjektSemestralny.Entities;

public class LedgerEntry
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid? UserId { get; set; }
    public decimal Amount { get; set; }
    public LedgerEntryType EntryType { get; set; }
    public DateTime CreatedAt { get; set; }
    public Order Order { get; set; } = null!;
    public User? User { get; set; } = null!;
}
