using KaucjaGoProjektSemestralny.Dtos.Orders;
using KaucjaGoProjektSemestralny.Dtos.OrderItems;
using KaucjaGoProjektSemestralny.Enums;
using KaucjaGoProjektSemestralny.Dtos.Pickup;

namespace KaucjaGoProjektSemestralny.Interfaces;

public interface IOrderService
{
    Task<OrderResponse> CreateAsync(CreateOrderRequest request, Guid clientId);
    Task<OrderResponse> GetByIdAsync(Guid id, Guid userId, UserRole userRole);
    Task<List<OrderResponse>> GetAllOrdersAsync(Guid userId, UserRole role);
    Task<OrderResponse> TakeOrderAsync(Guid orderId, Guid courierId);
    Task<OrderResponse> PickupOrderAsync(Guid orderId, Guid courierId, PickupOrderRequest request);
    Task<OrderResponse> CompleteOrderAsync(Guid orderId, Guid courierId);
    Task<List<OrderResponse>> GetAvailableOrdersAsync();
}
