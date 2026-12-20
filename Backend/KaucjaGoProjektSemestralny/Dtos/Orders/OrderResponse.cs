using KaucjaGoProjektSemestralny.Enums;

namespace KaucjaGoProjektSemestralny.Dtos.Orders;

public record OrderResponse(
    Guid Id,
    Guid ClientId,
    OrderStatus Status,
    string Street,
    string City,
    string PostalCode,
    string? Notes,
    long? CourierEarningsMinor,
    long? DepositAmountMinor,
    long? PlatformFeeMinor,
    DateTime CreatedAt,
    DateTime? AssignedAt,
    DateTime? PickedUpAt,
    DateTime? CompletedAt,
    List<OrderItemResponse> OrderItems,
    long? PickupFeeMinor,
    long? TarifFeeMinor,
    Guid TariffId
);
