using KaucjaGoProjektSemestralny.Interfaces;
using KaucjaGoProjektSemestralny.Entities;
using KaucjaGoProjektSemestralny.Dtos;
using KaucjaGoProjektSemestralny.Dtos.Pickup;
using KaucjaGoProjektSemestralny.Enums;
using KaucjaGoProjektSemestralny.Exceptions;
using KaucjaGoProjektSemestralny.Dtos.OrderItems;
using KaucjaGoProjektSemestralny.Dtos.Orders;
using Microsoft.AspNetCore.Http.HttpResults;

namespace KaucjaGoProjektSemestralny.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUserRepository _userRepository;
    private readonly ITariffRepository _tariffRepository;

    public OrderService(IOrderRepository orderRepository, IUserRepository userRepository,
        ITariffRepository tariffRepository)
    {
        _orderRepository = orderRepository;
        _userRepository = userRepository;
        _tariffRepository = tariffRepository;
    }

    public async Task<OrderResponse> CreateAsync(CreateOrderRequest request, Guid clientId)
    {
        if (request.Items is null || request.Items.Count == 0)
            throw new ArgumentException("Order must contain at least one item");
        var tariff = await _tariffRepository.GetByIdAsync(request.TariffId);

        if (tariff is null)
            throw new NotFoundException("Tariff not found");
        if (request.Items.Any(item => item.Quantity <= 0))
            throw new ArgumentOutOfRangeException(nameof(request.Items));
        var totalItems = request.Items.Sum(item => item.Quantity);
        if (totalItems < tariff.MinimumItems)
            throw new OrderConflictException(
                $"Order does not meet the minimum item requirement of {tariff.MinimumItems}.");
        var order = new Order
        {
            Id = Guid.NewGuid(),
            Status = OrderStatus.Created,
            CreatedAt = DateTime.UtcNow,
            ClientId = clientId,
            Street = request.Street,
            City = request.City,
            PostalCode = request.PostalCode,
            Notes = request.Notes,
            TariffId = tariff.Id,
            TariffFee = tariff.PickupFee
        };
        foreach (var item in request.Items)
        {
            var depositPerUnit = GetDepositPerUnit(item.PackagingType);
            var orderItem = new OrderItem
            {
                Id = Guid.NewGuid(),
                Order = order,
                OrderId = order.Id,
                DepositPerUnit = depositPerUnit,
                Quantity = item.Quantity,
                PackagingType = item.PackagingType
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

    public async Task<OrderResponse> TakeOrderAsync(Guid orderId, Guid courierId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order is null)
            throw new NotFoundException("Order not found");
        var courier = await _userRepository.GetByIdAsync(courierId);
        if (courier is null)
            throw new NotFoundException("Courier not found");
        if (courier.Role != UserRole.Courier)
            throw new CourierRoleException("Your role is not a courier");
        if (order.Status != OrderStatus.Created)
            throw new OrderConflictException("Only created orders can be assigned.");
        order.CourierId = courier.Id;
        order.Status = OrderStatus.Assigned;
        order.AssignedAt = DateTime.UtcNow;
        await _orderRepository.SaveChangesAsync();
        return MapToDto(order);
    }

    public async Task<OrderResponse> PickupOrderAsync(Guid orderId, PickupOrderRequest request)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order is null)
            throw new NotFoundException("Order not found");
        var user = await _userRepository.GetByIdAsync(request.CourierId);
        if (!order.OrderItems.Any())
            throw new InvalidOperationException("Order has no items");
        if (user is null)
            throw new NotFoundException("Courier not found");
        if (request.Items is null)
            throw new ArgumentNullException(nameof(request.Items));
        if (user.Role != UserRole.Courier)
            throw new CourierRoleException("Your role is not a courier");
        if (!order.OrderItems.All(item => request.Items.ContainsKey(item.Id)))
            throw new ArgumentException("All order items must be included in the request");
        if (order.Status != OrderStatus.Assigned)
            throw new OrderConflictException("Order is not assigned to pickup.");
        if (order.CourierId != request.CourierId)
            throw new WrongCourierException("This is not your order");
        if (request.Items.Keys.Any(id => order.OrderItems.All(item => item.Id != id)))
            throw new ArgumentException("You cannot pick up order items");
        if (request.Items.Values.Any(x => x.RejectedQuantity < 0))
            throw new ArgumentException("Rejected quantity cannot be negative.");
        if (request.Items.Values.Any(x => x.AcceptedQuantity < 0))
            throw new ArgumentException("Accepted quantity cannot be negative.");
        foreach (var item in order.OrderItems)
        {
            if (!request.Items.TryGetValue(item.Id, out var value))
                throw new ArgumentException("Missing order item");

            item.AcceptedQuantity = value.AcceptedQuantity;
            item.RejectedQuantity = value.RejectedQuantity;
        }

        order.Status = OrderStatus.PickedUp;
        order.PickedUpAt = DateTime.UtcNow;
        await _orderRepository.SaveChangesAsync();
        return MapToDto(order);
    }

    public async Task<OrderResponse> CompleteOrderAsync(Guid orderId, Guid courierId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order is null)
            throw new NotFoundException("Order not found");
        var courier = await _userRepository.GetByIdAsync(courierId);
        if (courier is null)
            throw new NotFoundException("Courier not found");
        if (courier.Role != UserRole.Courier)
            throw new CourierRoleException("Your role is not a courier");
        if (order.CourierId != courierId)
            throw new WrongCourierException("This is not your order");
        if (order.Status != OrderStatus.PickedUp)
            throw new OrderConflictException("Order is not picked up");
        if (order.OrderItems.Any(item =>
                item.AcceptedQuantity == null || item.RejectedQuantity == null))
        {
            throw new InvalidOperationException("All order items must have accepted and rejected quantities");
        }

        if (!order.OrderItems.Any())
            throw new InvalidOperationException("Order has no items");
        if (order.TariffFee is null)
            throw new InvalidOperationException("Order tariff fee is missing");
        var total = order.OrderItems.Sum(item => item.AcceptedQuantity!.Value * item.DepositPerUnit);
        order.DepositAmount = total;
        var totalAcceptedQuantity = order.OrderItems.Sum(item =>
            item.AcceptedQuantity!.Value);
        var pickupFee = Math.Min(order.TariffFee.Value, order.DepositAmount.Value);
        order.PickupFee = pickupFee;
        var courierEarnings = 7.00m + 0.04m * totalAcceptedQuantity;
        order.CourierEarnings = courierEarnings;
        var platformFee = pickupFee - courierEarnings;
        order.PlatformFee = platformFee;
        var completedAt = DateTime.UtcNow;
        var ledgerObject1 = new LedgerEntry
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            UserId = order.ClientId,
            Amount = order.DepositAmount!.Value,
            EntryType = LedgerEntryType.DepositReturn,
            CreatedAt = completedAt,
        };
        var ledgerObject2 = new LedgerEntry
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            UserId = courierId,
            Amount = courierEarnings,
            EntryType = LedgerEntryType.CourierPayment,
            CreatedAt = completedAt
        };
        var ledgerObject3 = new LedgerEntry
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            UserId = order.ClientId,
            Amount = -pickupFee,
            EntryType = LedgerEntryType.PickupFee,
            CreatedAt = completedAt
        };
        var ledgerObject4 = new LedgerEntry
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            UserId = courierId,
            Amount = -total,
            EntryType = LedgerEntryType.CourierDepositCollected,
            CreatedAt = completedAt
        };
        var ledgerObject5 = new LedgerEntry
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            UserId = null,
            Amount = platformFee,
            EntryType = LedgerEntryType.PlatformFee,
            CreatedAt = completedAt
        };
        order.LedgerEntries.Add(ledgerObject1);
        order.LedgerEntries.Add(ledgerObject2);
        order.LedgerEntries.Add(ledgerObject3);
        order.LedgerEntries.Add(ledgerObject4);
        order.LedgerEntries.Add(ledgerObject5);
        order.Status = OrderStatus.Completed;
        order.CompletedAt = completedAt;
        await _orderRepository.SaveChangesAsync();
        return MapToDto(order);
    }

    public async Task<List<OrderResponse>> GetAvailableOrdersAsync()
    {
        var orders = await _orderRepository.GetAvailableAsync();
        return orders.Select(MapToDto).ToList();
    }

    private static decimal GetDepositPerUnit(PackagingType packagingType)
    {
        return packagingType switch
        {
            PackagingType.PlasticBottle => 0.50m,
            PackagingType.MetalCan => 0.50m,
            PackagingType.ReusableGlassBottle => 1.00m,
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
            order.OrderItems.Select(MapToDto).ToList(),
            order.PickupFee,
            order.TariffFee,
            order.TariffId);
    }

    private static OrderItemResponse MapToDto(OrderItem orderItem)
    {
        return new OrderItemResponse(
            orderItem.Id,
            orderItem.PackagingType,
            orderItem.Quantity,
            orderItem.DepositPerUnit,
            orderItem.AcceptedQuantity,
            orderItem.RejectedQuantity);
    }
}
