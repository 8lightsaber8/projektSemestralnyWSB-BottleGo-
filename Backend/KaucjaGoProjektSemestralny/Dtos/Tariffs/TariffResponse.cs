namespace KaucjaGoProjektSemestralny.Dtos.Tariffs;

public record TariffResponse(
    Guid Id,
    string Name,
    long MonthlyFeeMinor,
    long PickupFeeMinor,
    int MinimumItems
);
