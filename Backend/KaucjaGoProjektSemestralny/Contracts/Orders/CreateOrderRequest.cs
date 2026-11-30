using KaucjaGoProjektSemestralny.Enums;
using System.ComponentModel.DataAnnotations;

namespace KaucjaGoProjektSemestralny.Contracts.Orders;


public class CreateOrderRequest
{
    [Required]
    [StringLength(150)]
    public string Street { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string PostalCode { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public List<CreateOrderItemRequest> Items { get; set; } = new();
    
    [MinLength(1)]
    public string Notes { get; set; } = string.Empty;
}

public class CreateOrderItemRequest
{
    [EnumDataType(typeof(PackagingType), ErrorMessage = "Packaging type is not valid")]
    public PackagingType PackagingType { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}