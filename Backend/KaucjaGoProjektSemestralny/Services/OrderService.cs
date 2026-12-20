using System.ComponentModel.DataAnnotations;
using KaucjaGoProjektSemestralny.Interfaces;
using KaucjaGoProjektSemestralny.Entities;
using KaucjaGoProjektSemestralny.Common.Results;
using KaucjaGoProjektSemestralny.Dtos.Pickup;
using KaucjaGoProjektSemestralny.Common.Utilities;
using KaucjaGoProjektSemestralny.Enums;
using KaucjaGoProjektSemestralny.Exceptions;
using KaucjaGoProjektSemestralny.Dtos.Orders;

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

    public async Task<Result<OrderResponse>> CreateAsync(CreateOrderRequest request, Guid clientId)
    {
        if (request.TariffId == Guid.Empty)
            return Result<OrderResponse>.Failure(
                ResultStatus.InvalidRequest,
                "Invalid tariff id"
            );
        if (clientId == Guid.Empty)
            return Result<OrderResponse>.Failure(ResultStatus.InvalidRequest, "ClientId is empty");
        if (request.Items is null || request.Items.Count == 0)
            return Result<OrderResponse>.Failure(ResultStatus.InvalidRequest, "Items cannot be empty.");
        var tariff = await _tariffRepository.GetByIdAsync(request.TariffId);

        if (tariff is null)
            return Result<OrderResponse>.Failure(ResultStatus.NotFound, "Tariff not found");
        if (request.Items.Any(item => item.Quantity <= 0))
            return Result<OrderResponse>.Failure(
                ResultStatus.InvalidRequest,
                "Invalid item quantity"
            );        var totalItems = request.Items.Sum(item => item.Quantity);
        if (totalItems < tariff.MinimumItems)
            return Result<OrderResponse>.Failure(ResultStatus.InvalidRequest,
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
        return Result<OrderResponse>.Success(MapToDto(order));
    }

    public async Task<Result<OrderResponse>> GetByIdAsync(Guid id, Guid userId, UserRole userRole)
    {
        if (id == Guid.Empty)
            return Result<OrderResponse>.Failure(ResultStatus.InvalidRequest, "Id is empty");
        var order = await _orderRepository.GetByIdAsync(id);
        if (order is null)
            return Result<OrderResponse>.Failure(ResultStatus.NotFound, "Order not found");

        if (userRole == UserRole.Admin)
        {
        }
        else if (userRole == UserRole.Client &&
                 order.ClientId != userId)
        {
          return Result<OrderResponse>.Failure(ResultStatus.Forbidden,
            "User is not a client.");
        }
        else if (userRole == UserRole.Courier &&
                 order.CourierId != userId)
        {
            return Result<OrderResponse>.Failure(ResultStatus.Forbidden, "You cannot access this order");
        }
        else if (userRole != UserRole.Client &&
                 userRole != UserRole.Courier)
        {
           return Result<OrderResponse>.Failure(ResultStatus.Forbidden, "Invalid user role.");
        }

        return Result<OrderResponse>.Success(MapToDto(order));
    }

    public async Task<List<OrderResponse>> GetAllOrdersAsync(Guid userId, UserRole userRole)
    {
        var orders = new List<Order>();
        if (userId == Guid.Empty)
        {
            throw new ForbiddenException("UserId is empty");
        }

        if (userRole == UserRole.Admin)
        {
            orders = await _orderRepository.GetAllAsync();
        }
        else if (userRole == UserRole.Courier)
        {
            orders = await _orderRepository.GetByCourierIdAsync(userId);
        }
        else if (userRole == UserRole.Client)
        {
            orders = await _orderRepository.GetByClientIdAsync(userId);
        }
        else
            throw new ForbiddenException("Invalid user role");

        return orders.Select(MapToDto).ToList();
    }

    public async Task<Result<OrderResponse>> TakeOrderAsync(
        Guid orderId,
        Guid courierId)
    {
        if (orderId == Guid.Empty)
            return Result<OrderResponse>.Failure(
                ResultStatus.InvalidRequest,
                "OrderId is empty.");

        if (courierId == Guid.Empty)
            return Result<OrderResponse>.Failure(
                ResultStatus.InvalidRequest,
                "CourierId is empty.");

        var order = await _orderRepository.GetByIdAsync(orderId);

        if (order is null)
            return Result<OrderResponse>.Failure(
                ResultStatus.NotFound,
                "Order not found.");

        var courier = await _userRepository.GetByIdAsync(courierId);
        if (courier is null)
            return Result<OrderResponse>.Failure(
                ResultStatus.NotFound,
                "Courier not found."
            );

        if (courier.Role != UserRole.Courier)
            return Result<OrderResponse>.Failure(
                ResultStatus.Forbidden,
                "Your role is not a courier."
            );

        if (order.Status != OrderStatus.Created)
            return Result<OrderResponse>.Failure(
                ResultStatus.Conflict,
                "Only created orders can be assigned."
            );
        order.CourierId = courier.Id;
        order.Status = OrderStatus.Assigned;
        order.AssignedAt = DateTime.UtcNow;
        await _orderRepository.SaveChangesAsync();
        return Result<OrderResponse>.Success(MapToDto(order));
    }


    public async Task<Result<OrderResponse>> PickupOrderAsync(Guid orderId, Guid courierId, PickupOrderRequest request)
    {
        if (orderId == Guid.Empty)
            return Result<OrderResponse>.Failure(
                ResultStatus.InvalidRequest,
                "OrderId is empty.");

        if (courierId == Guid.Empty)
            return Result<OrderResponse>.Failure(
                ResultStatus.InvalidRequest,
                "CourierId is empty.");
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order is null)
            return Result<OrderResponse>.Failure(
                ResultStatus.NotFound,
                "Order not found.");
        var courier = await _userRepository.GetByIdAsync(courierId);
        if (courier is null)
            return Result<OrderResponse>.Failure(
                ResultStatus.NotFound,
                "Courier not found.");
        if (courier.Role != UserRole.Courier)
            return Result<OrderResponse>.Failure(
                ResultStatus.Forbidden,
                "Your role is not a courier."
            );
        if (order.Status != OrderStatus.Assigned)
            return Result<OrderResponse>.Failure(
                ResultStatus.Conflict,
                "Only assigned orders can be picked up."
            );
        if (order.CourierId != courierId)
            return Result<OrderResponse>.Failure(
                ResultStatus.Forbidden,
                "This order is assigned to another courier."
            );

        if (request is null)
            return Result<OrderResponse>.Failure(
                ResultStatus.InvalidRequest,
                "Invalid request.");
        if (request.Items is null || request.Items.Count == 0)
            return Result<OrderResponse>.Failure(
                ResultStatus.InvalidRequest,
                "Request must contain items.");
        if (request.Items.Values.Any(x => x.RejectedQuantity < 0))
            return Result<OrderResponse>.Failure(
                ResultStatus.InvalidRequest,
                "Rejected quantity cannot be negative.");
        if (request.Items.Keys.Any(id => id == Guid.Empty))
            return Result<OrderResponse>.Failure(
                ResultStatus.InvalidRequest,
                "Order item ID cannot be empty.");
        if (request.Items.Values.Any(value => value is null))
        {
            return Result<OrderResponse>.Failure(
                ResultStatus.InvalidRequest,
                "Order item data cannot be null."
            );
        }
        if (!order.OrderItems.Any())
            return Result<OrderResponse>.Failure(
                ResultStatus.InvalidRequest,
                "Order has no items");
        if (request.Items.Keys.Any(id => order.OrderItems.All(item => item.Id != id)))
            return Result<OrderResponse>.Failure(
                ResultStatus.InvalidRequest,
                "You cannot pick up order items");

        if (order.OrderItems.Any(item => !request.Items.ContainsKey(item.Id)))
            return Result<OrderResponse>.Failure(
                ResultStatus.InvalidRequest,
                "All order items must be included."
            );
        if (request.Items.Values.Any(x => x.AcceptedQuantity < 0))
            return Result<OrderResponse>.Failure(
                ResultStatus.InvalidRequest,
                "Accepted quantity cannot be negative.");
        foreach (var item in order.OrderItems)
        {
            var value = request.Items[item.Id];
            if ((long)value.AcceptedQuantity + value.RejectedQuantity > item.Quantity)
                return Result<OrderResponse>.Failure(
                    ResultStatus.InvalidRequest,
                    $"Accepted and rejected quantities cannot exceed the ordered quantity for item {item.Id}.");


        }

        foreach (var item in order.OrderItems)
        {
            var value = request.Items[item.Id];

            item.AcceptedQuantity = value.AcceptedQuantity;
            item.RejectedQuantity = value.RejectedQuantity;
        }

        order.Status = OrderStatus.PickedUp;
        order.PickedUpAt = DateTime.UtcNow;
        await _orderRepository.SaveChangesAsync();
        return Result<OrderResponse>.Success(MapToDto(order));
    }

    public async Task<Result<OrderResponse>> CompleteOrderAsync(Guid orderId, Guid courierId)
    {
        if (orderId == Guid.Empty)
            return Result<OrderResponse>.Failure(
                ResultStatus.InvalidRequest,
                "OrderId is empty.");

        if (courierId == Guid.Empty)
            return Result<OrderResponse>.Failure(
                ResultStatus.InvalidRequest,
                "CourierId is empty.");
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order is null)
            return Result<OrderResponse>.Failure(
                ResultStatus.NotFound,
                "Order not found.");
        var courier = await _userRepository.GetByIdAsync(courierId);
        if (courier is null)
            return Result<OrderResponse>.Failure(
                ResultStatus.NotFound,
                "Courier not found.");
        if (courier.Role != UserRole.Courier)
            return Result<OrderResponse>.Failure(
                ResultStatus.Forbidden,
                "Your role is not a courier."
            );
        if (order.Status != OrderStatus.PickedUp)
            return Result<OrderResponse>.Failure(
                ResultStatus.Conflict,
                "Only picked up  orders can be completed"
            );
        if (order.CourierId != courierId)
            return Result<OrderResponse>.Failure(
                ResultStatus.Forbidden,
                "This is not your order");
        if (order.OrderItems.Any(item =>
                item.AcceptedQuantity == null || item.RejectedQuantity == null))
            return Result<OrderResponse>.Failure(
                ResultStatus.InvalidRequest,
                "All order items must have accepted and rejected quantities");

        if (!order.OrderItems.Any())
            return Result<OrderResponse>.Failure(
                ResultStatus.InvalidRequest,
                "Order has no items");
        if (order.TariffFee is null)
            return Result<OrderResponse>.Failure(
                ResultStatus.InvalidRequest,
                "Order tariff fee is missing");
        var total = order.OrderItems.Sum(item => item.AcceptedQuantity!.Value * item.DepositPerUnit);
        order.DepositAmount = total;
        var totalAcceptedQuantity = order.OrderItems.Sum(item =>
            item.AcceptedQuantity!.Value);
        var pickupFee = Math.Min(order.TariffFee.Value, order.DepositAmount.Value);
        order.PickupFee = pickupFee;

        var courierEarnings = 7.00m + 0.04m * totalAcceptedQuantity;
        order.CourierEarnings = courierEarnings;
        if (courierEarnings > pickupFee)
        {
            return Result<OrderResponse>.Failure(
                ResultStatus.InvalidRequest,
                "Courier earnings cannot exceed the pickup fee."
            );
        }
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
        return Result<OrderResponse>.Success(MapToDto(order));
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

            order.CourierEarnings.HasValue
                ? MoneyConverter.ToMinor(order.CourierEarnings.Value)
                : null,

            order.DepositAmount.HasValue
                ? MoneyConverter.ToMinor(order.DepositAmount.Value)
                : null,

            order.PlatformFee.HasValue
                ? MoneyConverter.ToMinor(order.PlatformFee.Value)
                : null,

            order.CreatedAt,
            order.AssignedAt,
            order.PickedUpAt,
            order.CompletedAt,

            order.OrderItems.Select(MapToDto).ToList(),

            order.PickupFee.HasValue
                ? MoneyConverter.ToMinor(order.PickupFee.Value)
                : null,

            order.TariffFee.HasValue
                ? MoneyConverter.ToMinor(order.TariffFee.Value)
                : null,

            order.TariffId
        );
    }

    private static OrderItemResponse MapToDto(OrderItem orderItem)
    {
        return new OrderItemResponse(
            orderItem.Id,
            orderItem.PackagingType,
            orderItem.Quantity,
            MoneyConverter.ToMinor(orderItem.DepositPerUnit),
            orderItem.AcceptedQuantity,
            orderItem.RejectedQuantity
        );
    }
}
