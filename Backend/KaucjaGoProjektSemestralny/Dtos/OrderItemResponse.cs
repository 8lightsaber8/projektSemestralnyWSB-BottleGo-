using KaucjaGoProjektSemestralny.Enums;

namespace KaucjaGoProjektSemestralny.Dtos;

public record OrderItemResponse(Guid Id,PackagingType PackagingType, int Quantity, decimal DepositPerUnit);