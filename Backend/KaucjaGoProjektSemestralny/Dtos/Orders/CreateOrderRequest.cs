using KaucjaGoProjektSemestralny.Enums;
using System.ComponentModel.DataAnnotations;
namespace KaucjaGoProjektSemestralny.Dtos.Orders;



public record CreateOrderRequest(
    Guid TariffId,
    [Required, StringLength(150, MinimumLength = 3)]
    string Street,

    [Required, StringLength(100, MinimumLength = 2)]
    string City,

    [Required, RegularExpression(@"^\d{2}-\d{3}$")]
    string PostalCode,

    [StringLength(500)]
    string? Notes,

    [Required, MinLength(1)]
    List<CreateOrderItemRequest> Items
);

public record CreateOrderItemRequest(
    PackagingType PackagingType,

    [Range(1, int.MaxValue)]
    int Quantity
);
