using System.ComponentModel.DataAnnotations;
namespace KaucjaGoProjektSemestralny.Dtos.Pickup;

public record PickupOrderItemRequest(
    [Range(0, int.MaxValue)] int AcceptedQuantity,
    [Range(0, int.MaxValue)] int RejectedQuantity
);
