using KaucjaGoProjektSemestralny.Interfaces;
using KaucjaGoProjektSemestralny.Entities;
using KaucjaGoProjektSemestralny.Contracts.Orders;
using KaucjaGoProjektSemestralny.Data;
using KaucjaGoProjektSemestralny.Dtos;
using KaucjaGoProjektSemestralny.Enums;

namespace KaucjaGoProjektSemestralny.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;

    public OrderService(IOrderRepository orderRepository) =>
        _orderRepository = orderRepository;

    public async Task<OrderResponse> CreateAsync(CreateOrderRequest request, Guid clientId)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));
        if (request.Items is null || request.Items.Count == 0)
            throw new ArgumentException("Order must have at least one position", nameof(request.Items));
        var order = new Order
        {
            Id = Guid.NewGuid(),
            ClientId = clientId,
            Status = OrderStatus.Created,
            Street = request.Street,
            City = request.City,
            PostalCode = request.PostalCode,
            Notes = request.Notes,
            CreatedAt = DateTime.UtcNow
        };
        foreach (var itemRequest in request.Items)
        {
            if (itemRequest.Quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero", nameof(request.Items));
            var orderItem = new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                PackagingType = itemRequest.PackagingType,
                Quantity = itemRequest.Quantity,
                DepositPerUnit = GetDepositPerUnit(itemRequest.PackagingType),
            };

            order.OrderItems.Add(orderItem);
        }

        await _orderRepository.AddAsync(order);
        await _orderRepository.SaveChangesAsync();
        return MapToDto(order);
    }

    public async Task<OrderResponse?> GetByIdAsync(Guid id)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        return order is null ? null : MapToDto(order);
    }

    public async Task<List<OrderResponse>> GetAllOrdersAsync()
    {
        var orders = await _orderRepository.GetAllAsync();
        return orders.Select(MapToDto).ToList();
    }
    private static decimal GetDepositPerUnit(PackagingType packagingType)
    {
        return packagingType switch
        {
            PackagingType.Bottle => 0.50m,
            PackagingType.Can => 0.50m,
            _ => throw new ArgumentOutOfRangeException(nameof(packagingType))
        };
    }

    private static OrderResponse MapToDto(Order order)
    {
        return new OrderResponse(
            order.Id,
            order.ClientId,
            order.Status,
            order.Street,
            order.City,
            order.PostalCode,
            order.Notes,
            order.CourierEarnings,
            order.DepositAmount,
            order.PlatformFee,
            order.CreatedAt,
            order.AssignedAt,
            order.PickedUpAt,
            order.CompletedAt,
            order.OrderItems.Select(MapToDto).ToList());
    }

    private static OrderItemResponse MapToDto(OrderItem orderItem)
    {
        return new OrderItemResponse(
            orderItem.Id,
            orderItem.PackagingType,
            orderItem.Quantity,
            orderItem.DepositPerUnit);
    }
}