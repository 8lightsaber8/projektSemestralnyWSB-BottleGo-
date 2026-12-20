using System.ComponentModel.DataAnnotations;

namespace KaucjaGoProjektSemestralny.Dtos.Tariffs;

public record CreateTariffRequest(
    [Required, MaxLength(50)]
    string Code,

    [Required, MaxLength(100)]
    string Name,

    [Range(0, long.MaxValue)]
    long MonthlyFeeMinor,

    [Range(0, long.MaxValue)]
    long PickupFeeMinor,

    [Range(1, int.MaxValue)]
    int MinimumItems
);
