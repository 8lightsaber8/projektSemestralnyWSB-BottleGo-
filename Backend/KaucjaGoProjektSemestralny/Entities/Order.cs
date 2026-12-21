    using KaucjaGoProjektSemestralny.Enums;
    namespace KaucjaGoProjektSemestralny.Entities;

    public class Order
    {
        public Guid Id { get; set; }
        public Guid ClientId { get; set; }
        public Guid? CourierId { get; set; }
        public Guid TariffId { get; set; }
        public OrderStatus  Status { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? AssignedAt { get; set; }
        public DateTime? PickedUpAt { get; set; }
        public DateTime? CancelledAt { get; set; }
        public decimal? DepositAmount { get; set; }
        public decimal? CourierEarnings { get; set; }
        public decimal? PlatformFee { get; set; }
        public DateTime? CompletedAt { get; set; }
        public User Client { get; set; } = null!;
        public User? Courier { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public ICollection<LedgerEntry> LedgerEntries { get; set; } = new List<LedgerEntry>();
        public Tariff Tariff { get; set; } = null!;
        public decimal? TariffFee { get; set; }
        public decimal? PickupFee { get; set; }
    }
