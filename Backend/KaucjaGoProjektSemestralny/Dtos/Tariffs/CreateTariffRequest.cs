using System.ComponentModel.DataAnnotations;
namespace KaucjaGoProjektSemestralny.Dtos.Tariffs;

public record CreateTariffRequest(
    [Required, StringLength(30, MinimumLength = 1)]
    string Name,
    [Range(0, double.MaxValue)] decimal MonthlyFee,
    [Range(0, double.MaxValue)] decimal PickupFee,
    [Range(1, int.MaxValue)] int MinimumItems
);
