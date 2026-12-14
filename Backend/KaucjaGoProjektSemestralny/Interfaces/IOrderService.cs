using KaucjaGoProjektSemestralny.Dtos.Orders;
using KaucjaGoProjektSemestralny.Dtos.OrderItems;
using KaucjaGoProjektSemestralny.Enums;
using KaucjaGoProjektSemestralny.Dtos.Pickup;
using KaucjaGoProjektSemestralny.Common.Results;

namespace KaucjaGoProjektSemestralny.Interfaces;

public interface IOrderService
{
    Task<Result<OrderResponse>> CreateAsync(CreateOrderRequest request, Guid clientId);
    Task<Result<OrderResponse>> GetByIdAsync(Guid id, Guid userId, UserRole userRole);
    Task<List<OrderResponse>> GetAllOrdersAsync(Guid userId, UserRole role);
    Task<Result<OrderResponse>> TakeOrderAsync(Guid orderId, Guid courierId);
    Task<Result<OrderResponse>> PickupOrderAsync(Guid orderId, Guid courierId, PickupOrderRequest request);
    Task<Result<OrderResponse>> CompleteOrderAsync(Guid orderId, Guid courierId);
    Task<List<OrderResponse>> GetAvailableOrdersAsync();
}
