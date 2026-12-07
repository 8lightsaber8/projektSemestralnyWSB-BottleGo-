using KaucjaGoProjektSemestralny.Entities;

namespace KaucjaGoProjektSemestralny.Dtos.Tariffs;

public record TariffResponse(
    Guid Id,
    string Name,
    decimal MonthlyFee,
    decimal PickupFee,
    int MinimumItems
);
