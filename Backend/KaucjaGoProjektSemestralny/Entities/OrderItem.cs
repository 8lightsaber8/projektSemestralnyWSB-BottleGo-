using KaucjaGoProjektSemestralny.Enums;

namespace KaucjaGoProjektSemestralny.Entities;

public class OrderItem
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public PackagingType PackagingType { get; set; }
    public int Quantity { get; set; }
    public decimal DepositPerUnit { get; set; }
    public Order Order { get; set; } = null!;
    public int? AcceptedQuantity { get; set; }
    public int? RejectedQuantity { get; set; }
}
