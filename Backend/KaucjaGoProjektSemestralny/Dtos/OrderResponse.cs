using KaucjaGoProjektSemestralny.Enums;
using KaucjaGoProjektSemestralny.Entities;

namespace KaucjaGoProjektSemestralny.Dtos;

public record OrderResponse(
    Guid Id,
    Guid ClientId,
    OrderStatus Status,
    string Street,
    string City,
    string PostalCode,
    string? Notes,
    decimal? CourierEarnings,
    decimal? DepositAmount,
    decimal? PlatformFee,
    DateTime CreatedAt,
    DateTime? AssignedAt,
    DateTime? PickedUpAt,
    DateTime? CompletedAt,
    List<OrderItemResponse> OrderItems);