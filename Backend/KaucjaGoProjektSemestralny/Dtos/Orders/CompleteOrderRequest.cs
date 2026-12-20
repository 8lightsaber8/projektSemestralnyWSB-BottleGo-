namespace KaucjaGoProjektSemestralny.Dtos.Orders;

public record CompleteOrderRequest(
    Dictionary<Guid, CompleteOrderItemRequest> Items
);

public record CompleteOrderItemRequest(
    int AcceptedQuantity,
    int RejectedQuantity
);
