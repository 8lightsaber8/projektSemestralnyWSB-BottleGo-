using KaucjaGoProjektSemestralny.Enums;

namespace KaucjaGoProjektSemestralny.Dtos.Orders;

public record OrderItemResponse(
    Guid Id,
    PackagingType PackagingType,
    int Quantity,
    long DepositPerUnitMinor,
    int? AcceptedQuantity,
    int? RejectedQuantity
);
