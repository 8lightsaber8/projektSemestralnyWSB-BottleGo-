namespace KaucjaGoProjektSemestralny.Dtos.Pickup;

public record PickupOrderRequest(
    Guid CourierId,
    Dictionary<Guid, PickupOrderItemRequest> Items
);
