using KaucjaGoProjektSemestralny.Enums;
using System.ComponentModel.DataAnnotations;
using KaucjaGoProjektSemestralny.Attributes;
namespace KaucjaGoProjektSemestralny.Dtos.Orders;



public record CreateOrderRequest(
    [NotEmptyGuid]
    Guid TariffId,
    [Required, MaxLength(200)]
    string Street,

    [Required, MaxLength(100)]
    string City,

    [Required, RegularExpression(@"^\d{2}-\d{3}$"), MaxLength(20)]
    string PostalCode,

    [StringLength(500)]
    string? Notes,

    [Required, MinLength(1)]
    List<CreateOrderItemRequest> Items
);

public record CreateOrderItemRequest(
    [EnumDataType(typeof(PackagingType)), Required]
    PackagingType PackagingType,

    [Range(1, int.MaxValue)]
    int Quantity
);
