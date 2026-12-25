using KaucjaGoProjektSemestralny.Common.Results;
using KaucjaGoProjektSemestralny.Dtos.Orders;
using KaucjaGoProjektSemestralny.Entities;
using KaucjaGoProjektSemestralny.Enums;
using KaucjaGoProjektSemestralny.Exceptions;
using KaucjaGoProjektSemestralny.Interfaces;
using KaucjaGoProjektSemestralny.Services;
using Moq;

namespace KaucjaGoProjektSemestralny.UnitTests.Services;

public class OrderServiceTests
{
    private static Order CreateOrder(
        Guid? id = null,
        Guid? clientId = null,
        Guid? courierId = null)
    {
        return new Order
        {
            Id = id ?? Guid.NewGuid(),
            ClientId = clientId ?? Guid.NewGuid(),
            CourierId = courierId,
            TariffId = Guid.NewGuid(),
            Status = OrderStatus.Created,
            Street = "Test Street 10",
            City = "Warsaw",
            PostalCode = "00-001",
            Notes = "Test notes",
            CreatedAt = DateTime.UtcNow
        };
    }

    private static User CreateUser(
        Guid? id = null,
        UserRole role = UserRole.Courier)
    {
        return new User
        {
            Id = id ?? Guid.NewGuid(),
            Email = "test@example.com",
            PasswordHash = "testHash",
            FirstName = "Test",
            LastName = "User",
            Role = role,
            CreatedAt = DateTime.UtcNow
        };
    }

    private static Order CreatePickedUpOrder(Guid courierId)
    {
        var order = CreateOrder(courierId: courierId);

        order.Status = OrderStatus.PickedUp;
        order.TariffFee = 20m;

        order.OrderItems.Add(new OrderItem
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            PackagingType = PackagingType.PlasticBottle,
            Quantity = 10,
            DepositPerUnit = 0.50m
        });

        return order;
    }

    private static CompleteOrderRequest CreateCompletionRequest(
        Order order,
        int acceptedQuantity = 10,
        int rejectedQuantity = 0)
    {
        return new CompleteOrderRequest(
            order.OrderItems.ToDictionary(
                item => item.Id,
                _ => new CompleteOrderItemRequest(
                    acceptedQuantity,
                    rejectedQuantity)));
    }

    private void SetupCompletionScenario(Order order, User courier)
    {
        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(order.Id))
            .ReturnsAsync(order);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(courier.Id))
            .ReturnsAsync(courier);
    }

    private readonly Mock<IOrderRepository> _orderRepositoryMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<ITariffRepository> _tariffRepositoryMock;
    private readonly OrderService _orderService;

    public OrderServiceTests()
    {
        _orderRepositoryMock = new Mock<IOrderRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _tariffRepositoryMock = new Mock<ITariffRepository>();

        _orderService = new OrderService(
            _orderRepositoryMock.Object,
            _userRepositoryMock.Object,
            _tariffRepositoryMock.Object);
    }

    private static CreateOrderRequest CreateValidRequest(
        Guid? tariffId = null,
        List<CreateOrderItemRequest>? items = null)
    {
        return new CreateOrderRequest(
            tariffId ?? Guid.NewGuid(),
            "Test Street 10",
            "Warsaw",
            "00-001",
            "Test notes",
            items ??
            [
                new CreateOrderItemRequest(PackagingType.PlasticBottle, 10),
                new CreateOrderItemRequest(PackagingType.MetalCan, 10)
            ]);
    }

    private static Tariff CreateTariff(
        Guid? id = null,
        int minimumItems = 10,
        decimal pickupFee = 3.00m)
    {
        return new Tariff
        {
            Id = id ?? Guid.NewGuid(),
            Code = "BASIC",
            Name = "Basic",
            MonthlyFee = 2.00m,
            PickupFee = pickupFee,
            MinimumItems = minimumItems
        };
    }

    private void SetupClient(Guid clientId)
    {
        var client = CreateUser(
            id: clientId,
            role: UserRole.Client);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(clientId))
            .ReturnsAsync(client);
    }

    [Fact]
    public async Task CreateAsync_Ok_ReturnsCreatedOrder()
    {
        var clientId = Guid.NewGuid();
        SetupClient(clientId);
        var tariff = CreateTariff();

        var request = CreateValidRequest(tariff.Id);

        _tariffRepositoryMock
            .Setup(x => x.GetByIdAsync(tariff.Id))
            .ReturnsAsync(tariff);

        Order? createdOrder = null;

        _orderRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Order>()))
            .Callback<Order>(order => createdOrder = order)
            .Returns(Task.CompletedTask);

        var result = await _orderService.CreateAsync(request, clientId);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.NotNull(createdOrder);

        Assert.NotEqual(Guid.Empty, result.Value.Id);
        Assert.Equal(clientId, result.Value.ClientId);
        Assert.Equal(OrderStatus.Created, result.Value.Status);

        Assert.Equal("Test Street 10", result.Value.Street);
        Assert.Equal("Warsaw", result.Value.City);
        Assert.Equal("00-001", result.Value.PostalCode);
        Assert.Equal("Test notes", result.Value.Notes);

        Assert.Equal(tariff.Id, result.Value.TariffId);
        Assert.Equal(300, result.Value.TarifFeeMinor);

        Assert.Equal(2, result.Value.OrderItems.Count);

        Assert.Equal(10, result.Value.OrderItems[0].Quantity);
        Assert.Equal(50, result.Value.OrderItems[0].DepositPerUnitMinor);

        Assert.Equal(10, result.Value.OrderItems[1].Quantity);
        Assert.Equal(50, result.Value.OrderItems[1].DepositPerUnitMinor);

        Assert.Equal(clientId, createdOrder.ClientId);
        Assert.Equal(OrderStatus.Created, createdOrder.Status);
        Assert.Equal(3.00m, createdOrder.TariffFee);
        Assert.Equal(2, createdOrder.OrderItems.Count);

        _orderRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Order>()),
            Times.Once);

        _orderRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_EmptyTariffId_ReturnsInvalidRequest()
    {
        var request = CreateValidRequest(Guid.Empty);

        var result = await _orderService.CreateAsync(request, Guid.NewGuid());

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("TARIFF_INVALID_ID", result.Code);

        _tariffRepositoryMock.Verify(
            x => x.GetByIdAsync(It.IsAny<Guid>()),
            Times.Never);

        _orderRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Order>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_EmptyClientId_ReturnsInvalidRequest()
    {
        var tariffId = Guid.NewGuid();
        var request = CreateValidRequest(tariffId);

        var result = await _orderService.CreateAsync(request, Guid.Empty);

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("CLIENT_INVALID_ID", result.Code);

        _tariffRepositoryMock.Verify(
            x => x.GetByIdAsync(It.IsAny<Guid>()),
            Times.Never);

        _orderRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Order>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_EmptyItems_ReturnsInvalidRequest()
    {
        var clientId = Guid.NewGuid();
        SetupClient(clientId);

        var request = CreateValidRequest(items: []);

        var result = await _orderService.CreateAsync(request, clientId);

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("ORDER_ITEMS_EMPTY", result.Code);

        _tariffRepositoryMock.Verify(
            x => x.GetByIdAsync(It.IsAny<Guid>()),
            Times.Never);

        _orderRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Order>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_TariffDoesNotExist_ReturnsNotFound()
    {
        var tariffId = Guid.NewGuid();
        var clientId = Guid.NewGuid();
        SetupClient(clientId);

        var request = CreateValidRequest(tariffId);

        _tariffRepositoryMock
            .Setup(x => x.GetByIdAsync(tariffId))
            .ReturnsAsync((Tariff?)null);

        var result = await _orderService.CreateAsync(request, clientId);

        Assert.Equal(ResultStatus.NotFound, result.Status);
        Assert.Equal("TARIFF_NOT_FOUND", result.Code);

        _orderRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Order>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_InvalidItemQuantity_ReturnsInvalidRequest()
    {
        var tariff = CreateTariff();
        var clientId = Guid.NewGuid();
        SetupClient(clientId);

        var request = CreateValidRequest(
            tariff.Id,
            [
                new CreateOrderItemRequest(PackagingType.PlasticBottle, 0)
            ]);

        _tariffRepositoryMock
            .Setup(x => x.GetByIdAsync(tariff.Id))
            .ReturnsAsync(tariff);

        var result = await _orderService.CreateAsync(request, clientId);

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("ORDER_INVALID_ITEM_QUANTITY", result.Code);

        _orderRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Order>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_BelowMinimumItems_ReturnsInvalidRequest()
    {
        var tariff = CreateTariff(minimumItems: 20);
        var clientId = Guid.NewGuid();
        SetupClient(clientId);

        var request = CreateValidRequest(
            tariff.Id,
            [
                new CreateOrderItemRequest(PackagingType.PlasticBottle, 5),
                new CreateOrderItemRequest(PackagingType.MetalCan, 5)
            ]);

        _tariffRepositoryMock
            .Setup(x => x.GetByIdAsync(tariff.Id))
            .ReturnsAsync(tariff);

        var result = await _orderService.CreateAsync(request, clientId);

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("ORDER_MINIMUM_ITEMS_NOT_MET", result.Code);

        _orderRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Order>()),
            Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_ClientOwnsOrder_ReturnsOrder()
    {
        var clientId = Guid.NewGuid();
        var order = CreateOrder(clientId: clientId);

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(order.Id))
            .ReturnsAsync(order);

        var result = await _orderService.GetByIdAsync(
            order.Id,
            clientId,
            UserRole.Client);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(order.Id, result.Value.Id);
        Assert.Equal(clientId, result.Value.ClientId);
    }

    [Fact]
    public async Task GetByIdAsync_AssignedCourier_ReturnsOrder()
    {
        var courierId = Guid.NewGuid();
        var order = CreateOrder(courierId: courierId);

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(order.Id))
            .ReturnsAsync(order);

        var result = await _orderService.GetByIdAsync(
            order.Id,
            courierId,
            UserRole.Courier);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(order.Id, result.Value.Id);
    }

    [Fact]
    public async Task GetByIdAsync_Admin_ReturnsOrder()
    {
        var order = CreateOrder();

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(order.Id))
            .ReturnsAsync(order);

        var result = await _orderService.GetByIdAsync(
            order.Id,
            Guid.NewGuid(),
            UserRole.Admin);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(order.Id, result.Value.Id);
    }

    [Fact]
    public async Task GetByIdAsync_OrderDoesNotExist_ReturnsNotFound()
    {
        var orderId = Guid.NewGuid();

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(orderId))
            .ReturnsAsync((Order?)null);

        var result = await _orderService.GetByIdAsync(
            orderId,
            Guid.NewGuid(),
            UserRole.Client);

        Assert.Equal(ResultStatus.NotFound, result.Status);
        Assert.Equal("ORDER_NOT_FOUND", result.Code);
    }

    [Fact]
    public async Task GetByIdAsync_EmptyOrderId_ReturnsInvalidRequest()
    {
        var result = await _orderService.GetByIdAsync(
            Guid.Empty,
            Guid.NewGuid(),
            UserRole.Client);

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("ORDER_INVALID_ID", result.Code);

        _orderRepositoryMock.Verify(
            x => x.GetByIdAsync(It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_ClientDoesNotOwnOrder_ReturnsForbidden()
    {
        var order = CreateOrder();
        var anotherClientId = Guid.NewGuid();

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(order.Id))
            .ReturnsAsync(order);

        var result = await _orderService.GetByIdAsync(
            order.Id,
            anotherClientId,
            UserRole.Client);

        Assert.Equal(ResultStatus.Forbidden, result.Status);
        Assert.Equal("ORDER_ACCESS_FORBIDDEN", result.Code);
    }

    [Fact]
    public async Task GetByIdAsync_CourierIsNotAssignedToOrder_ReturnsForbidden()
    {
        var assignedCourierId = Guid.NewGuid();
        var anotherCourierId = Guid.NewGuid();

        var order = CreateOrder(courierId: assignedCourierId);

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(order.Id))
            .ReturnsAsync(order);

        var result = await _orderService.GetByIdAsync(
            order.Id,
            anotherCourierId,
            UserRole.Courier);

        Assert.Equal(ResultStatus.Forbidden, result.Status);
        Assert.Equal("ORDER_ACCESS_FORBIDDEN", result.Code);
    }

    [Fact]
    public async Task GetByIdAsync_InvalidRole_ReturnsForbidden()
    {
        var order = CreateOrder();

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(order.Id))
            .ReturnsAsync(order);

        var result = await _orderService.GetByIdAsync(
            order.Id,
            Guid.NewGuid(),
            (UserRole)999);

        Assert.Equal(ResultStatus.Forbidden, result.Status);
        Assert.Equal("USER_INVALID_ROLE", result.Code);
    }

    [Fact]
    public async Task GetAllOrdersAsync_Admin_ReturnsAllOrders()
    {
        var adminId = Guid.NewGuid();

        var orders = new List<Order>
        {
            CreateOrder(),
            CreateOrder(),
            CreateOrder()
        };

        _orderRepositoryMock
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(orders);

        var result = await _orderService.GetAllOrdersAsync(
            adminId,
            UserRole.Admin);

        Assert.Equal(3, result.Count);

        _orderRepositoryMock.Verify(
            x => x.GetAllAsync(),
            Times.Once);

        _orderRepositoryMock.Verify(
            x => x.GetByClientIdAsync(It.IsAny<Guid>()),
            Times.Never);

        _orderRepositoryMock.Verify(
            x => x.GetByCourierIdAsync(It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task GetAllOrdersAsync_Courier_ReturnsAssignedOrders()
    {
        var courierId = Guid.NewGuid();

        var orders = new List<Order>
        {
            CreateOrder(courierId: courierId),
            CreateOrder(courierId: courierId)
        };

        _orderRepositoryMock
            .Setup(x => x.GetByCourierIdAsync(courierId))
            .ReturnsAsync(orders);

        var result = await _orderService.GetAllOrdersAsync(
            courierId,
            UserRole.Courier);

        Assert.Equal(2, result.Count);

        _orderRepositoryMock.Verify(
            x => x.GetByCourierIdAsync(courierId),
            Times.Once);

        _orderRepositoryMock.Verify(
            x => x.GetAllAsync(),
            Times.Never);

        _orderRepositoryMock.Verify(
            x => x.GetByClientIdAsync(It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task GetAllOrdersAsync_Client_ReturnsOwnOrders()
    {
        var clientId = Guid.NewGuid();

        var orders = new List<Order>
        {
            CreateOrder(clientId: clientId),
            CreateOrder(clientId: clientId)
        };

        _orderRepositoryMock
            .Setup(x => x.GetByClientIdAsync(clientId))
            .ReturnsAsync(orders);

        var result = await _orderService.GetAllOrdersAsync(
            clientId,
            UserRole.Client);

        Assert.Equal(2, result.Count);

        _orderRepositoryMock.Verify(
            x => x.GetByClientIdAsync(clientId),
            Times.Once);

        _orderRepositoryMock.Verify(
            x => x.GetAllAsync(),
            Times.Never);

        _orderRepositoryMock.Verify(
            x => x.GetByCourierIdAsync(It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task GetAllOrdersAsync_EmptyUserId_ThrowsForbiddenException()
    {
        await Assert.ThrowsAsync<ForbiddenException>(() => _orderService.GetAllOrdersAsync(
            Guid.Empty,
            UserRole.Client));

        _orderRepositoryMock.Verify(
            x => x.GetAllAsync(),
            Times.Never);

        _orderRepositoryMock.Verify(
            x => x.GetByClientIdAsync(It.IsAny<Guid>()),
            Times.Never);

        _orderRepositoryMock.Verify(
            x => x.GetByCourierIdAsync(It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task GetAllOrdersAsync_InvalidRole_ThrowsForbiddenException()
    {
        var userId = Guid.NewGuid();

        await Assert.ThrowsAsync<ForbiddenException>(() => _orderService.GetAllOrdersAsync(
            userId,
            (UserRole)999));

        _orderRepositoryMock.Verify(
            x => x.GetAllAsync(),
            Times.Never);

        _orderRepositoryMock.Verify(
            x => x.GetByClientIdAsync(It.IsAny<Guid>()),
            Times.Never);

        _orderRepositoryMock.Verify(
            x => x.GetByCourierIdAsync(It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task TakeOrderAsync_Ok_AssignsCourierToOrder()
    {
        var order = CreateOrder();
        var courier = CreateUser();

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(order.Id))
            .ReturnsAsync(order);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(courier.Id))
            .ReturnsAsync(courier);

        var result = await _orderService.TakeOrderAsync(
            order.Id,
            courier.Id);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);

        Assert.Equal(courier.Id, order.CourierId);
        Assert.Equal(OrderStatus.Assigned, order.Status);
        Assert.NotNull(order.AssignedAt);

        Assert.Equal(OrderStatus.Assigned, result.Value.Status);

        _orderRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task TakeOrderAsync_EmptyOrderId_ReturnsInvalidRequest()
    {
        var result = await _orderService.TakeOrderAsync(
            Guid.Empty,
            Guid.NewGuid());

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("ORDER_INVALID_ID", result.Code);

        _orderRepositoryMock.Verify(
            x => x.GetByIdAsync(It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task TakeOrderAsync_EmptyCourierId_ReturnsInvalidRequest()
    {
        var result = await _orderService.TakeOrderAsync(
            Guid.NewGuid(),
            Guid.Empty);

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("COURIER_INVALID_ID", result.Code);

        _orderRepositoryMock.Verify(
            x => x.GetByIdAsync(It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task TakeOrderAsync_OrderDoesNotExist_ReturnsNotFound()
    {
        var orderId = Guid.NewGuid();

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(orderId))
            .ReturnsAsync((Order?)null);

        var result = await _orderService.TakeOrderAsync(
            orderId,
            Guid.NewGuid());

        Assert.Equal(ResultStatus.NotFound, result.Status);
        Assert.Equal("ORDER_NOT_FOUND", result.Code);

        _userRepositoryMock.Verify(
            x => x.GetByIdAsync(It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task TakeOrderAsync_CourierDoesNotExist_ReturnsNotFound()
    {
        var order = CreateOrder();
        var courierId = Guid.NewGuid();

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(order.Id))
            .ReturnsAsync(order);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(courierId))
            .ReturnsAsync((User?)null);

        var result = await _orderService.TakeOrderAsync(
            order.Id,
            courierId);

        Assert.Equal(ResultStatus.NotFound, result.Status);
        Assert.Equal("COURIER_NOT_FOUND", result.Code);
    }

    [Fact]
    public async Task TakeOrderAsync_UserIsNotCourier_ReturnsForbidden()
    {
        var order = CreateOrder();
        var user = CreateUser(role: UserRole.Client);

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(order.Id))
            .ReturnsAsync(order);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id))
            .ReturnsAsync(user);

        var result = await _orderService.TakeOrderAsync(
            order.Id,
            user.Id);

        Assert.Equal(ResultStatus.Forbidden, result.Status);
        Assert.Equal("COURIER_ROLE_REQUIRED", result.Code);

        Assert.Null(order.CourierId);
        Assert.Equal(OrderStatus.Created, order.Status);

        _orderRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task TakeOrderAsync_OrderIsNotCreated_ReturnsConflict()
    {
        var order = CreateOrder();
        order.Status = OrderStatus.Assigned;

        var courier = CreateUser();

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(order.Id))
            .ReturnsAsync(order);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(courier.Id))
            .ReturnsAsync(courier);

        var result = await _orderService.TakeOrderAsync(
            order.Id,
            courier.Id);

        Assert.Equal(ResultStatus.Conflict, result.Status);
        Assert.Equal("ORDER_NOT_AVAILABLE_FOR_ASSIGNMENT", result.Code);

        _orderRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task PickupOrderAsync_Ok_ChangesOrderStatusToPickedUp()
    {
        var courier = CreateUser();
        var order = CreateOrder(courierId: courier.Id);
        order.Status = OrderStatus.Assigned;

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(order.Id))
            .ReturnsAsync(order);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(courier.Id))
            .ReturnsAsync(courier);

        var result = await _orderService.PickupOrderAsync(
            order.Id,
            courier.Id);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);

        Assert.Equal(OrderStatus.PickedUp, order.Status);
        Assert.NotNull(order.PickedUpAt);
        Assert.Equal(OrderStatus.PickedUp, result.Value.Status);

        _orderRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task PickupOrderAsync_EmptyOrderId_ReturnsInvalidRequest()
    {
        var result = await _orderService.PickupOrderAsync(
            Guid.Empty,
            Guid.NewGuid());

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("ORDER_INVALID_ID", result.Code);
    }

    [Fact]
    public async Task PickupOrderAsync_EmptyCourierId_ReturnsInvalidRequest()
    {
        var result = await _orderService.PickupOrderAsync(
            Guid.NewGuid(),
            Guid.Empty);

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("COURIER_INVALID_ID", result.Code);
    }

    [Fact]
    public async Task PickupOrderAsync_OrderDoesNotExist_ReturnsNotFound()
    {
        var orderId = Guid.NewGuid();

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(orderId))
            .ReturnsAsync((Order?)null);

        var result = await _orderService.PickupOrderAsync(
            orderId,
            Guid.NewGuid());

        Assert.Equal(ResultStatus.NotFound, result.Status);
        Assert.Equal("ORDER_NOT_FOUND", result.Code);

        _userRepositoryMock.Verify(
            x => x.GetByIdAsync(It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task PickupOrderAsync_CourierDoesNotExist_ReturnsNotFound()
    {
        var courierId = Guid.NewGuid();
        var order = CreateOrder(courierId: courierId);
        order.Status = OrderStatus.Assigned;

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(order.Id))
            .ReturnsAsync(order);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(courierId))
            .ReturnsAsync((User?)null);

        var result = await _orderService.PickupOrderAsync(
            order.Id,
            courierId);

        Assert.Equal(ResultStatus.NotFound, result.Status);
        Assert.Equal("COURIER_NOT_FOUND", result.Code);
    }

    [Fact]
    public async Task PickupOrderAsync_UserIsNotCourier_ReturnsForbidden()
    {
        var user = CreateUser(role: UserRole.Client);
        var order = CreateOrder(courierId: user.Id);
        order.Status = OrderStatus.Assigned;

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(order.Id))
            .ReturnsAsync(order);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(user.Id))
            .ReturnsAsync(user);

        var result = await _orderService.PickupOrderAsync(
            order.Id,
            user.Id);

        Assert.Equal(ResultStatus.Forbidden, result.Status);
        Assert.Equal("COURIER_ROLE_REQUIRED", result.Code);

        Assert.Equal(OrderStatus.Assigned, order.Status);

        _orderRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task PickupOrderAsync_OrderIsNotAssigned_ReturnsConflict()
    {
        var courier = CreateUser();
        var order = CreateOrder(courierId: courier.Id);
        order.Status = OrderStatus.Created;

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(order.Id))
            .ReturnsAsync(order);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(courier.Id))
            .ReturnsAsync(courier);

        var result = await _orderService.PickupOrderAsync(
            order.Id,
            courier.Id);

        Assert.Equal(ResultStatus.Conflict, result.Status);
        Assert.Equal("ORDER_NOT_AVAILABLE_FOR_PICKUP", result.Code);

        _orderRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task PickupOrderAsync_OrderBelongsToAnotherCourier_ReturnsForbidden()
    {
        var assignedCourierId = Guid.NewGuid();
        var anotherCourier = CreateUser();

        var order = CreateOrder(courierId: assignedCourierId);
        order.Status = OrderStatus.Assigned;

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(order.Id))
            .ReturnsAsync(order);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(anotherCourier.Id))
            .ReturnsAsync(anotherCourier);

        var result = await _orderService.PickupOrderAsync(
            order.Id,
            anotherCourier.Id);

        Assert.Equal(ResultStatus.Forbidden, result.Status);
        Assert.Equal("ORDER_ASSIGNED_TO_ANOTHER_COURIER", result.Code);

        Assert.Equal(OrderStatus.Assigned, order.Status);

        _orderRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task CompleteOrderAsync_EmptyOrderId_ReturnsInvalidRequest()
    {
        var result = await _orderService.CompleteOrderAsync(
            Guid.Empty,
            Guid.NewGuid(),
            new CompleteOrderRequest(new()));

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("ORDER_INVALID_ID", result.Code);
    }

    [Fact]
    public async Task CompleteOrderAsync_EmptyCourierId_ReturnsInvalidRequest()
    {
        var result = await _orderService.CompleteOrderAsync(
            Guid.NewGuid(),
            Guid.Empty,
            new CompleteOrderRequest(new()));

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("COURIER_INVALID_ID", result.Code);
    }

    [Fact]
    public async Task CompleteOrderAsync_OrderDoesNotExist_ReturnsNotFound()
    {
        var orderId = Guid.NewGuid();

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(orderId))
            .ReturnsAsync((Order?)null);

        var result = await _orderService.CompleteOrderAsync(
            orderId,
            Guid.NewGuid(),
            new CompleteOrderRequest(new()));

        Assert.Equal(ResultStatus.NotFound, result.Status);
        Assert.Equal("ORDER_NOT_FOUND", result.Code);

        _userRepositoryMock.Verify(
            x => x.GetByIdAsync(It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task CompleteOrderAsync_CourierDoesNotExist_ReturnsNotFound()
    {
        var courierId = Guid.NewGuid();
        var order = CreatePickedUpOrder(courierId);

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(order.Id))
            .ReturnsAsync(order);

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(courierId))
            .ReturnsAsync((User?)null);

        var result = await _orderService.CompleteOrderAsync(
            order.Id,
            courierId,
            CreateCompletionRequest(order));

        Assert.Equal(ResultStatus.NotFound, result.Status);
        Assert.Equal("COURIER_NOT_FOUND", result.Code);
    }

    [Fact]
    public async Task CompleteOrderAsync_UserIsNotCourier_ReturnsForbidden()
    {
        var user = CreateUser(role: UserRole.Client);
        var order = CreatePickedUpOrder(user.Id);

        SetupCompletionScenario(order, user);

        var result = await _orderService.CompleteOrderAsync(
            order.Id,
            user.Id,
            CreateCompletionRequest(order));

        Assert.Equal(ResultStatus.Forbidden, result.Status);
        Assert.Equal("COURIER_ROLE_REQUIRED", result.Code);

        _orderRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task CompleteOrderAsync_OrderIsNotPickedUp_ReturnsConflict()
    {
        var courier = CreateUser();
        var order = CreatePickedUpOrder(courier.Id);

        order.Status = OrderStatus.Assigned;

        SetupCompletionScenario(order, courier);

        var result = await _orderService.CompleteOrderAsync(
            order.Id,
            courier.Id,
            CreateCompletionRequest(order));

        Assert.Equal(ResultStatus.Conflict, result.Status);
        Assert.Equal("ORDER_NOT_READY_FOR_COMPLETION", result.Code);
    }

    [Fact]
    public async Task CompleteOrderAsync_OrderBelongsToAnotherCourier_ReturnsForbidden()
    {
        var assignedCourierId = Guid.NewGuid();
        var anotherCourier = CreateUser();

        var order = CreatePickedUpOrder(assignedCourierId);

        SetupCompletionScenario(order, anotherCourier);

        var result = await _orderService.CompleteOrderAsync(
            order.Id,
            anotherCourier.Id,
            CreateCompletionRequest(order));

        Assert.Equal(ResultStatus.Forbidden, result.Status);
        Assert.Equal("ORDER_ASSIGNED_TO_ANOTHER_COURIER", result.Code);
    }

    [Fact]
    public async Task CompleteOrderAsync_TariffFeeIsNull_ReturnsInvalidRequest()
    {
        var courier = CreateUser();
        var order = CreatePickedUpOrder(courier.Id);

        order.TariffFee = null;

        SetupCompletionScenario(order, courier);

        var result = await _orderService.CompleteOrderAsync(
            order.Id,
            courier.Id,
            CreateCompletionRequest(order));

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("ORDER_TARIFF_FEE_MISSING", result.Code);
    }

    [Fact]
    public async Task CompleteOrderAsync_RequestIsNull_ReturnsInvalidRequest()
    {
        var courier = CreateUser();
        var order = CreatePickedUpOrder(courier.Id);

        SetupCompletionScenario(order, courier);

        var result = await _orderService.CompleteOrderAsync(
            order.Id,
            courier.Id,
            null!);

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("ORDER_INVALID_COMPLETION_REQUEST", result.Code);
    }

    [Fact]
    public async Task CompleteOrderAsync_RequestContainsNoItems_ReturnsInvalidRequest()
    {
        var courier = CreateUser();
        var order = CreatePickedUpOrder(courier.Id);

        SetupCompletionScenario(order, courier);

        var result = await _orderService.CompleteOrderAsync(
            order.Id,
            courier.Id,
            new CompleteOrderRequest(new()));

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("ORDER_COMPLETION_ITEMS_EMPTY", result.Code);
    }

    [Fact]
    public async Task CompleteOrderAsync_ItemIsNull_ReturnsInvalidRequest()
    {
        var courier = CreateUser();
        var order = CreatePickedUpOrder(courier.Id);

        var request = new CompleteOrderRequest(
            new Dictionary<Guid, CompleteOrderItemRequest>
            {
                [order.OrderItems.First().Id] = null!
            });

        SetupCompletionScenario(order, courier);

        var result = await _orderService.CompleteOrderAsync(
            order.Id, courier.Id, request);

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("ORDER_COMPLETION_ITEM_NULL", result.Code);
    }

    [Fact]
    public async Task CompleteOrderAsync_ItemIdIsEmpty_ReturnsInvalidRequest()
    {
        var courier = CreateUser();
        var order = CreatePickedUpOrder(courier.Id);

        var request = new CompleteOrderRequest(
            new Dictionary<Guid, CompleteOrderItemRequest>
            {
                [Guid.Empty] = new(1, 0)
            });

        SetupCompletionScenario(order, courier);

        var result = await _orderService.CompleteOrderAsync(
            order.Id, courier.Id, request);

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("ORDER_ITEM_INVALID_ID", result.Code);
    }

    [Fact]
    public async Task CompleteOrderAsync_AcceptedQuantityIsNegative_ReturnsInvalidRequest()
    {
        var courier = CreateUser();
        var order = CreatePickedUpOrder(courier.Id);
        var request = CreateCompletionRequest(order, -1, 0);

        SetupCompletionScenario(order, courier);

        var result = await _orderService.CompleteOrderAsync(
            order.Id, courier.Id, request);

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("ORDER_ACCEPTED_QUANTITY_NEGATIVE", result.Code);
    }

    [Fact]
    public async Task CompleteOrderAsync_RejectedQuantityIsNegative_ReturnsInvalidRequest()
    {
        var courier = CreateUser();
        var order = CreatePickedUpOrder(courier.Id);
        var request = CreateCompletionRequest(order, 0, -1);

        SetupCompletionScenario(order, courier);

        var result = await _orderService.CompleteOrderAsync(
            order.Id, courier.Id, request);

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("ORDER_REJECTED_QUANTITY_NEGATIVE", result.Code);
    }

    [Fact]
    public async Task CompleteOrderAsync_OrderHasNoItems_ReturnsInvalidRequest()
    {
        var courier = CreateUser();
        var order = CreatePickedUpOrder(courier.Id);

        order.OrderItems.Clear();

        var request = new CompleteOrderRequest(
            new Dictionary<Guid, CompleteOrderItemRequest>
            {
                [Guid.NewGuid()] = new(1, 0)
            });

        SetupCompletionScenario(order, courier);

        var result = await _orderService.CompleteOrderAsync(
            order.Id, courier.Id, request);

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("ORDER_HAS_NO_ITEMS", result.Code);
    }

    [Fact]
    public async Task CompleteOrderAsync_UnknownItemId_ReturnsInvalidRequest()
    {
        var courier = CreateUser();
        var order = CreatePickedUpOrder(courier.Id);

        var request = new CompleteOrderRequest(
            new Dictionary<Guid, CompleteOrderItemRequest>
            {
                [Guid.NewGuid()] = new(1, 0)
            });

        SetupCompletionScenario(order, courier);

        var result = await _orderService.CompleteOrderAsync(
            order.Id, courier.Id, request);

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("ORDER_ITEM_NOT_FOUND", result.Code);
    }

    [Fact]
    public async Task CompleteOrderAsync_RequestDoesNotContainAllItems_ReturnsInvalidRequest()
    {
        var courier = CreateUser();
        var order = CreatePickedUpOrder(courier.Id);

        order.OrderItems.Add(new OrderItem
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            PackagingType = PackagingType.MetalCan,
            Quantity = 5,
            DepositPerUnit = 0.50m
        });

        var request = new CompleteOrderRequest(
            new Dictionary<Guid, CompleteOrderItemRequest>
            {
                [order.OrderItems.First().Id] = new(5, 0)
            });

        SetupCompletionScenario(order, courier);

        var result = await _orderService.CompleteOrderAsync(
            order.Id, courier.Id, request);

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("ORDER_COMPLETION_ITEMS_INCOMPLETE", result.Code);
    }

    [Fact]
    public async Task CompleteOrderAsync_QuantitiesExceedOrderedQuantity_CompletesOrder()
    {
        var courier = CreateUser();
        var order = CreatePickedUpOrder(courier.Id);
        var request = CreateCompletionRequest(order, 8, 3);

        SetupCompletionScenario(order, courier);

        var result = await _orderService.CompleteOrderAsync(
            order.Id, courier.Id, request);

        Assert.Equal(ResultStatus.Success, result.Status);
    }

    [Fact]
    public async Task CompleteOrderAsync_Ok_CalculatesFinancialsAndCreatesLedgerEntries()
    {
        var courier = CreateUser();
        var order = CreatePickedUpOrder(courier.Id);

        order.OrderItems.First().Quantity = 200;
        order.OrderItems.First().DepositPerUnit = 0.50m;
        order.TariffFee = 20m;

        var request = CreateCompletionRequest(order, 200, 0);

        SetupCompletionScenario(order, courier);

        var result = await _orderService.CompleteOrderAsync(
            order.Id,
            courier.Id,
            request);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);

        // Финансовые значения
        Assert.Equal(100m, order.DepositAmount);
        Assert.Equal(15m, order.CourierEarnings);
        Assert.Equal(20m, order.PickupFee);
        Assert.Equal(5m, order.PlatformFee);

        // Статус заказа
        Assert.Equal(OrderStatus.Completed, order.Status);
        Assert.NotNull(order.CompletedAt);

        // Данные позиции
        var item = order.OrderItems.Single();

        Assert.Equal(200, item.AcceptedQuantity);
        Assert.Equal(0, item.RejectedQuantity);

        // Ledger
        Assert.Equal(5, order.LedgerEntries.Count);

        Assert.Contains(order.LedgerEntries,
            x => x.EntryType == LedgerEntryType.DepositReturn
                 && x.Amount == 100m
                 && x.UserId == order.ClientId);

        Assert.Contains(order.LedgerEntries,
            x => x.EntryType == LedgerEntryType.CourierPayment
                 && x.Amount == 15m
                 && x.UserId == courier.Id);

        Assert.Contains(order.LedgerEntries,
            x => x.EntryType == LedgerEntryType.PickupFee
                 && x.Amount == -20m
                 && x.UserId == order.ClientId);

        Assert.Contains(order.LedgerEntries,
            x => x.EntryType == LedgerEntryType.CourierDepositCollected
                 && x.Amount == -100m
                 && x.UserId == courier.Id);

        Assert.Contains(order.LedgerEntries,
            x => x.EntryType == LedgerEntryType.PlatformFee
                 && x.Amount == 5m
                 && x.UserId == null);

        _orderRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task CompleteOrderAsync_CourierEarningsExceedPickupFee_CompletesOrder()
    {
        var courier = CreateUser();
        var order = CreatePickedUpOrder(courier.Id);

        order.TariffFee = 5m;

        var request = CreateCompletionRequest(order, 10, 0);

        SetupCompletionScenario(order, courier);

        var result = await _orderService.CompleteOrderAsync(
            order.Id,
            courier.Id,
            request);

        Assert.Equal(ResultStatus.Success, result.Status);
        Assert.True(order.PlatformFee < 0);
        Assert.NotEmpty(order.LedgerEntries);

        _orderRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task CompleteOrderAsync_CourierEarningsEqualPickupFee_CompletesSuccessfully()
    {
        var courier = CreateUser();
        var order = CreatePickedUpOrder(courier.Id);

        order.TariffFee = 7.40m;
        order.OrderItems.First().DepositPerUnit = 0.74m;

        var request = CreateCompletionRequest(order, 10, 0);

        SetupCompletionScenario(order, courier);

        var result = await _orderService.CompleteOrderAsync(
            order.Id,
            courier.Id,
            request);

        Assert.True(result.IsSuccess);

        Assert.Equal(7.40m, order.PickupFee);
        Assert.Equal(7.40m, order.CourierEarnings);
        Assert.Equal(0m, order.PlatformFee);

        Assert.Equal(5, order.LedgerEntries.Count);

        var platformEntry = order.LedgerEntries.Single(x => x.EntryType == LedgerEntryType.PlatformFee);

        Assert.Equal(0m, platformEntry.Amount);
    }

    [Fact]
    public async Task CancelOrderAsync_EmptyOrderId_ReturnsInvalidRequest()
    {
        var userId = Guid.NewGuid();

        var result = await _orderService.CancelOrderAsync(
            Guid.Empty,
            userId,
            UserRole.Client);

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("ORDER_INVALID_ID", result.Code);

        _orderRepositoryMock.Verify(
            x => x.GetByIdAsync(It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task CancelOrderAsync_EmptyUserId_ReturnsInvalidRequest()
    {
        var orderId = Guid.NewGuid();

        var result = await _orderService.CancelOrderAsync(
            orderId,
            Guid.Empty,
            UserRole.Client);

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("USER_INVALID_ID", result.Code);

        _orderRepositoryMock.Verify(
            x => x.GetByIdAsync(It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task CancelOrderAsync_InvalidRole_ReturnsForbidden()
    {
        var orderId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        var result = await _orderService.CancelOrderAsync(
            orderId,
            userId,
            UserRole.Courier);

        Assert.Equal(ResultStatus.Forbidden, result.Status);
        Assert.Equal("ORDER_CANCELLATION_FORBIDDEN", result.Code);

        _orderRepositoryMock.Verify(
            x => x.GetByIdAsync(It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task CancelOrderAsync_OrderNotFound_ReturnsNotFound()
    {
        var orderId = Guid.NewGuid();
        var userId = Guid.NewGuid();

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(orderId))
            .ReturnsAsync((Order?)null);

        var result = await _orderService.CancelOrderAsync(
            orderId,
            userId,
            UserRole.Client);

        Assert.Equal(ResultStatus.NotFound, result.Status);
        Assert.Equal("ORDER_NOT_FOUND", result.Code);
    }

    [Fact]
    public async Task CancelOrderAsync_ClientCancelsAnotherClientsOrder_ReturnsForbidden()
    {
        var order = CreateOrder();
        var anotherClientId = Guid.NewGuid();

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(order.Id))
            .ReturnsAsync(order);

        var result = await _orderService.CancelOrderAsync(
            order.Id,
            anotherClientId,
            UserRole.Client);

        Assert.Equal(ResultStatus.Forbidden, result.Status);
        Assert.Equal("ORDER_ACCESS_FORBIDDEN", result.Code);

        _orderRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }

    [Theory]
    [InlineData(OrderStatus.PickedUp)]
    [InlineData(OrderStatus.Completed)]
    [InlineData(OrderStatus.Cancelled)]
    public async Task CancelOrderAsync_InvalidOrderStatus_ReturnsConflict(
        OrderStatus status)
    {
        var clientId = Guid.NewGuid();
        var order = CreateOrder(clientId: clientId);

        order.Status = status;

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(order.Id))
            .ReturnsAsync(order);

        var result = await _orderService.CancelOrderAsync(
            order.Id,
            clientId,
            UserRole.Client);

        Assert.Equal(ResultStatus.Conflict, result.Status);
        Assert.Equal("ORDER_CANNOT_BE_CANCELLED", result.Code);

        _orderRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task CancelOrderAsync_ClientCancelsCreatedOrder_ReturnsSuccess()
    {
        var clientId = Guid.NewGuid();
        var order = CreateOrder(clientId: clientId);

        order.Status = OrderStatus.Created;

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(order.Id))
            .ReturnsAsync(order);

        var result = await _orderService.CancelOrderAsync(
            order.Id,
            clientId,
            UserRole.Client);

        Assert.True(result.IsSuccess);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.NotNull(order.CancelledAt);

        Assert.Equal(order.Id, result.Value!.Id);
        Assert.Equal(OrderStatus.Cancelled, result.Value.Status);

        _orderRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task CancelOrderAsync_AdminCancelsAssignedOrder_ReturnsSuccess()
    {
        var adminId = Guid.NewGuid();
        var order = CreateOrder();

        order.Status = OrderStatus.Assigned;

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync(order.Id))
            .ReturnsAsync(order);

        var result = await _orderService.CancelOrderAsync(
            order.Id,
            adminId,
            UserRole.Admin);

        Assert.True(result.IsSuccess);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.NotNull(order.CancelledAt);

        Assert.Equal(order.Id, result.Value!.Id);
        Assert.Equal(OrderStatus.Cancelled, result.Value.Status);

        _orderRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task GetAvailableOrdersAsync_ReturnsAvailableOrders()
    {
        var orders = new List<Order>
        {
            CreateOrder(),
            CreateOrder()
        };

        _orderRepositoryMock
            .Setup(x => x.GetAvailableAsync())
            .ReturnsAsync(orders);

        var result = await _orderService.GetAvailableOrdersAsync();

        Assert.Equal(2, result.Count);

        Assert.Equal(orders[0].Id, result[0].Id);
        Assert.Equal(orders[1].Id, result[1].Id);

        Assert.All(result, order =>
            Assert.Equal(OrderStatus.Created, order.Status));

        _orderRepositoryMock.Verify(
            x => x.GetAvailableAsync(),
            Times.Once);
    }

    [Fact]
    public async Task GetAvailableOrdersAsync_NoOrders_ReturnsEmptyList()
    {
        _orderRepositoryMock
            .Setup(x => x.GetAvailableAsync())
            .ReturnsAsync(new List<Order>());

        var result = await _orderService.GetAvailableOrdersAsync();

        Assert.NotNull(result);
        Assert.Empty(result);

        _orderRepositoryMock.Verify(
            x => x.GetAvailableAsync(),
            Times.Once);
    }

    [Fact]
    public async Task GetAvailableOrdersAsync_MapsFinancialValuesToMinorUnits()
    {
        var order = CreateOrder();

        order.TariffFee = 12.50m;
        order.DepositAmount = 20m;
        order.CourierEarnings = 7.40m;
        order.PlatformFee = 5.10m;
        order.PickupFee = 12.50m;

        _orderRepositoryMock
            .Setup(x => x.GetAvailableAsync())
            .ReturnsAsync(new List<Order> { order });

        var result = await _orderService.GetAvailableOrdersAsync();

        var response = Assert.Single(result);

        Assert.Equal(1250L, response.TarifFeeMinor);
        Assert.Equal(2000L, response.DepositAmountMinor);
        Assert.Equal(740L, response.CourierEarningsMinor);
        Assert.Equal(510L, response.PlatformFeeMinor);
        Assert.Equal(1250L, response.PickupFeeMinor);
    }

    [Fact]
    public async Task CompleteOrderAsync_PlusTariffWith100AcceptedUnits_CalculatesNegativePlatformFee()
    {
        var courier = CreateUser();
        var order = CreatePickedUpOrder(courier.Id);

        // TariffFee — сохранённая стоимость забора для этого заказа.
        order.TariffFee = 7.99m;
        order.OrderItems.First().Quantity = 100;

        var request = CreateCompletionRequest(order, 100, 0);

        SetupCompletionScenario(order, courier);

        var result = await _orderService.CompleteOrderAsync(
            order.Id,
            courier.Id,
            request);

        Assert.True(result.IsSuccess);

        Assert.Equal(50m, order.DepositAmount);
        Assert.Equal(11m, order.CourierEarnings);
        Assert.Equal(7.99m, order.PickupFee);
        Assert.Equal(-3.01m, order.PlatformFee);

        Assert.Equal(5, order.LedgerEntries.Count);
        Assert.Equal(0m, order.LedgerEntries.Sum(x => x.Amount));

        Assert.Contains(order.LedgerEntries,
            x => x.EntryType == LedgerEntryType.PlatformFee
                 && x.Amount == -3.01m
                 && x.UserId == null);

        _orderRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }
    [Fact]
    public async Task CompleteOrderAsync_ZeroAcceptedUnits_CalculatesNegativePlatformFee()
    {
        var courier = CreateUser();
        var order = CreatePickedUpOrder(courier.Id);

        var request = CreateCompletionRequest(order, 0, 0);

        SetupCompletionScenario(order, courier);

        var result = await _orderService.CompleteOrderAsync(
            order.Id,
            courier.Id,
            request);

        Assert.True(result.IsSuccess);

        Assert.Equal(0m, order.DepositAmount);
        Assert.Equal(7m, order.CourierEarnings);
        Assert.Equal(0m, order.PickupFee);
        Assert.Equal(-7m, order.PlatformFee);

        Assert.Equal(5, order.LedgerEntries.Count);
        Assert.Equal(0m, order.LedgerEntries.Sum(x => x.Amount));

        Assert.Contains(order.LedgerEntries,
            x => x.EntryType == LedgerEntryType.CourierPayment
                 && x.Amount == 7m
                 && x.UserId == courier.Id);

        Assert.Contains(order.LedgerEntries,
            x => x.EntryType == LedgerEntryType.PlatformFee
                 && x.Amount == -7m
                 && x.UserId == null);

        _orderRepositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }
}
