using KaucjaGoProjektSemestralny.Dtos.Orders;
using KaucjaGoProjektSemestralny.Enums;
using KaucjaGoProjektSemestralny.Common.Results;

namespace KaucjaGoProjektSemestralny.Interfaces;

public interface IOrderService
{
    Task<Result<OrderResponse>> CreateAsync(
        CreateOrderRequest request,
        Guid clientId);

    Task<Result<OrderResponse>> GetByIdAsync(
        Guid id,
        Guid userId,
        UserRole userRole);

    Task<List<OrderResponse>> GetAllOrdersAsync(
        Guid userId,
        UserRole role);

    Task<Result<OrderResponse>> TakeOrderAsync(
        Guid orderId,
        Guid courierId);

    Task<Result<OrderResponse>> PickupOrderAsync(
        Guid orderId,
        Guid courierId);

    Task<Result<OrderResponse>> CompleteOrderAsync(
        Guid orderId,
        Guid courierId,
        CompleteOrderRequest request);

    Task<Result<OrderResponse>> CancelOrderAsync(
        Guid orderId,
        Guid userId,
        UserRole userRole);

    Task<List<OrderResponse>> GetAvailableOrdersAsync();
}
