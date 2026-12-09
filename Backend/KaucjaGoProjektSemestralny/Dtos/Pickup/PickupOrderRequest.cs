namespace KaucjaGoProjektSemestralny.Dtos.Pickup;

public record PickupOrderRequest(
    Dictionary<Guid, PickupOrderItemRequest> Items
);
