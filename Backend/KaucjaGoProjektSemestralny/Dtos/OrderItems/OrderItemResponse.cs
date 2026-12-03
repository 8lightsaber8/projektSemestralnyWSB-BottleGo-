using KaucjaGoProjektSemestralny.Enums;

namespace KaucjaGoProjektSemestralny.Dtos.Orders;

public record OrderItemResponse(Guid Id,PackagingType PackagingType, int Quantity, decimal DepositPerUnit, int? AcceptedQuantity, int? RejectedQuantity);
