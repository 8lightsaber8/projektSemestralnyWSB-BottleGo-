namespace KaucjaGoProjektSemestralny.Entities;

public class Tariff
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal MonthlyFee { get; set; }
    public decimal PickupFee { get; set; }
    public int MinimumItems { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public string Code { get; set; } = null!;
}
