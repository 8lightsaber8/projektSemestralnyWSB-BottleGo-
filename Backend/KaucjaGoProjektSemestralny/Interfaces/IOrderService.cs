using KaucjaGoProjektSemestralny.Entities;
using KaucjaGoProjektSemestralny.Contracts.Orders;
using KaucjaGoProjektSemestralny.Dtos;

namespace KaucjaGoProjektSemestralny.Interfaces;

public interface IOrderService
{
    Task<OrderResponse> CreateAsync(CreateOrderRequest request, Guid clientId);
    Task<OrderResponse?> GetByIdAsync(Guid id);
    Task<List<OrderResponse>> GetAllOrdersAsync();
    Task<OrderResponse?> AssignCourierAsync(Guid orderId, Guid courierId);
}
