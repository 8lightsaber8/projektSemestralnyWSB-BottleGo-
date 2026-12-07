using KaucjaGoProjektSemestralny.Dtos.Orders;
using KaucjaGoProjektSemestralny.Dtos.OrderItems;
using KaucjaGoProjektSemestralny.Dtos;
using KaucjaGoProjektSemestralny.Dtos.Pickup;

namespace KaucjaGoProjektSemestralny.Interfaces;

public interface IOrderService
{
    Task<OrderResponse> CreateAsync(CreateOrderRequest request, Guid clientId);
    Task<OrderResponse?> GetByIdAsync(Guid id);
    Task<List<OrderResponse>> GetAllOrdersAsync();
    Task<OrderResponse> TakeOrderAsync(Guid orderId, Guid courierId);
    Task<OrderResponse> PickupOrderAsync(Guid orderId, PickupOrderRequest request);
    Task<OrderResponse> CompleteOrderAsync(Guid orderId, Guid courierId);
    Task<List<OrderResponse>> GetAvailableOrdersAsync();
}
