// using KaucjaGoProjektSemestralny.Entities;
// using KaucjaGoProjektSemestralny.Services;
// using KaucjaGoProjektSemestralny.Interfaces;
// using KaucjaGoProjektSemestralny.Common.Results;
// using KaucjaGoProjektSemestralny.Dtos.Orders;
// using KaucjaGoProjektSemestralny.Dtos.Pickup;
// using KaucjaGoProjektSemestralny.Enums;
// using Moq;
//
// namespace KaucjaGoProjektSemestralny.UnitTests.Services;
//
// public class OrderServiceTests
// {
//     private readonly Mock<IOrderRepository> _repositoryMock;
//     private readonly Mock<IUserRepository> _userRepository;
//     private readonly Mock<ITariffRepository> _tariffRepository;
//     private readonly OrderService _orderService;
//
//     public OrderServiceTests()
//     {
//         _repositoryMock = new Mock<IOrderRepository>();
//         _userRepository = new Mock<IUserRepository>();
//         _tariffRepository = new Mock<ITariffRepository>();
//         _orderService = new OrderService(
//             _repositoryMock.Object, _userRepository.Object, _tariffRepository.Object);
//     }
//
//     [Fact]
//     public async Task CreateAsync_WhenRequestIsValid_ReturnsCreatedOrder()
//     {
//         var tariffId = Guid.NewGuid();
//         var clientId = Guid.NewGuid();
//         var order = new CreateOrderRequest(tariffId, "street", "city", "02-672", "notes",
//             new List<CreateOrderItemRequest>
//             {
//                 new CreateOrderItemRequest(PackagingType.MetalCan, 2)
//             });
//         _tariffRepository.Setup(x => x.GetByIdAsync(tariffId))
//             .ReturnsAsync(new Tariff
//             {
//                 Id = tariffId,
//                 MinimumItems = 1
//             });
//         var result = await _orderService.CreateAsync(order, clientId);
//         Assert.True(result.IsSuccess);
//         Assert.NotNull(result.Value);
//         Assert.Equal("street", result.Value.Street);
//         Assert.Equal("city", result.Value.City);
//         Assert.Equal("02-672", result.Value.PostalCode);
//         Assert.NotEqual(Guid.Empty, result.Value.Id);
//         Assert.Equal(clientId, result.Value.ClientId);
//         _repositoryMock.Verify(x => x.AddAsync(It.Is<Order>(o => o.Street == "street"
//                                                                  && o.City == "city"
//                                                                  && o.PostalCode == "02-672"
//                                                                  && o.OrderItems.Count == 1)), Times.Once);
//         _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
//     }
//
//     [Fact]
//     public async Task CreateAsync_WhenTariffDoesNotExist_ReturnsNotFound()
//     {
//         var tariffId = Guid.NewGuid();
//         var clientId = Guid.NewGuid();
//         var order = new CreateOrderRequest(tariffId, "street", "city", "02-672", "notes",
//             new List<CreateOrderItemRequest>
//             {
//                 new CreateOrderItemRequest(PackagingType.MetalCan, 2)
//             });
//         _tariffRepository.Setup(x => x.GetByIdAsync(tariffId))
//             .ReturnsAsync((Tariff?)null);
//         var result = await _orderService.CreateAsync(order, clientId);
//         Assert.False(result.IsSuccess);
//         Assert.Equal(ResultStatus.NotFound, result.Status);
//         _repositoryMock.Verify(x => x.AddAsync(It.Is<Order>(o => o.Street == "street"
//                                                                  && o.City == "city"
//                                                                  && o.PostalCode == "02-672"
//                                                                  && o.OrderItems.Count == 1)), Times.Never);
//         _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
//     }
//
//     [Fact]
//     public async Task CreateAsync_WhenTariffIdIsEmpty_ReturnsInvalidRequest()
//     {
//         var tariffId = Guid.Empty;
//         var clientId = Guid.NewGuid();
//         var order = new CreateOrderRequest(tariffId, "street", "city", "02-672", "notes",
//             new List<CreateOrderItemRequest>
//             {
//                 new CreateOrderItemRequest(PackagingType.MetalCan, 2)
//             });
//         var result = await _orderService.CreateAsync(order, clientId);
//         Assert.False(result.IsSuccess);
//         Assert.Equal(ResultStatus.InvalidRequest, result.Status);
//         _repositoryMock.Verify(x => x.AddAsync(It.Is<Order>(o => o.Street == "street"
//                                                                  && o.City == "city"
//                                                                  && o.PostalCode == "02-672"
//                                                                  && o.OrderItems.Count == 1)), Times.Never);
//         _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
//         _tariffRepository.Verify(
//             x => x.GetByIdAsync(It.IsAny<Guid>()),
//             Times.Never
//         );
//     }
//
//     [Fact]
//     public async Task CreateAsync_WhenItemsAreEmpty_ReturnsInvalidRequest()
//     {
//         var tariffId = Guid.NewGuid();
//         var clientId = Guid.NewGuid();
//         var order = new CreateOrderRequest(tariffId, "street", "city", "02-672", "notes",
//             new List<CreateOrderItemRequest>());
//         var result = await _orderService.CreateAsync(order, clientId);
//         Assert.False(result.IsSuccess);
//         Assert.Equal(ResultStatus.InvalidRequest, result.Status);
//         Assert.Empty(order.Items);
//         _repositoryMock.Verify(x => x.AddAsync(It.Is<Order>(o => o.Street == "street"
//                                                                  && o.City == "city"
//                                                                  && o.PostalCode == "02-672"
//                                                                  && o.OrderItems.Count == 1)), Times.Never);
//         _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
//         _tariffRepository.Verify(
//             x => x.GetByIdAsync(It.IsAny<Guid>()),
//             Times.Never
//         );
//     }
//
//     [Fact]
//     public async Task CreateAsync_WhenQuantityIsInvalid_ReturnsInvalidRequest()
//     {
//         var tariffId = Guid.NewGuid();
//         var clientId = Guid.NewGuid();
//         var order = new CreateOrderRequest(tariffId, "street", "city", "02-672", "notes",
//             new List<CreateOrderItemRequest>
//             {
//                 new CreateOrderItemRequest(PackagingType.MetalCan, -1)
//             });
//         var tariff = new Tariff
//         {
//             Id = tariffId,
//             Name = "Tariff"
//         };
//         _tariffRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
//             .ReturnsAsync(tariff);
//         var result = await _orderService.CreateAsync(order, clientId);
//         Assert.False(result.IsSuccess);
//         Assert.Equal(ResultStatus.InvalidRequest, result.Status);
//         _repositoryMock.Verify(x => x.AddAsync(It.Is<Order>(o => o.Street == "street"
//                                                                  && o.City == "city"
//                                                                  && o.PostalCode == "02-672"
//                                                                  && o.OrderItems.Count == 1)), Times.Never);
//         _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
//     }
//
//     [Fact]
//     public async Task CreateAsync_WhenMinimumItemsIsNotMet_ReturnsInvalidRequest()
//     {
//         var tariffId = Guid.NewGuid();
//         var clientId = Guid.NewGuid();
//         var order = new CreateOrderRequest(tariffId, "street", "city", "02-672", "notes",
//             new List<CreateOrderItemRequest>
//             {
//                 new CreateOrderItemRequest(PackagingType.MetalCan, 19)
//             });
//         var tariff = new Tariff
//         {
//             Id = tariffId,
//             Name = "Tariff",
//             MinimumItems = 20
//         };
//         _tariffRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
//             .ReturnsAsync(tariff);
//         var result = await _orderService.CreateAsync(order, clientId);
//         Assert.False(result.IsSuccess);
//         Assert.Equal(ResultStatus.InvalidRequest, result.Status);
//         _repositoryMock.Verify(x => x.AddAsync(It.Is<Order>(o => o.Street == "street"
//                                                                  && o.City == "city"
//                                                                  && o.PostalCode == "02-672"
//                                                                  && o.OrderItems.Count == 1)), Times.Never);
//         _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
//     }
//
//     [Fact]
//     public async Task GetByIdAsync_WhenOrderExists_ReturnsOrder()
//     {
//         var orderId = Guid.NewGuid();
//         var userId = Guid.NewGuid();
//         var order = new Order
//         {
//             Id = orderId,
//             CourierId = userId,
//             Street = "street"
//         };
//         _repositoryMock.Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
//             .ReturnsAsync(order);
//         var result = await _orderService.GetByIdAsync(orderId, userId, UserRole.Courier);
//         Assert.Equal(ResultStatus.Success, result.Status);
//         Assert.NotNull(result.Value);
//         Assert.Equal("street", result.Value.Street);
//     }
//
//     [Fact]
//     public async Task GetByIdAsync_WhenOrderDoesNotExist_ReturnsNotFound()
//     {
//         var orderId = Guid.NewGuid();
//         var userId = Guid.NewGuid();
//         _repositoryMock.Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
//             .ReturnsAsync((Order?)null);
//         var result = await _orderService.GetByIdAsync(orderId, userId, UserRole.Courier);
//         Assert.Equal(ResultStatus.NotFound, result.Status);
//         _repositoryMock.Verify(x => x.GetByIdAsync(orderId), Times.Once);
//     }
//
//     [Fact]
//     public async Task GetByIdAsync_WhenIdIsEmpty_ReturnsInvalidRequest()
//     {
//         var orderId = Guid.Empty;
//         var userId = Guid.NewGuid();
//         var order = new Order();
//         _repositoryMock.Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
//             .ReturnsAsync(order);
//         var result = await _orderService.GetByIdAsync(orderId, userId, UserRole.Courier);
//         Assert.Equal(ResultStatus.InvalidRequest, result.Status);
//         _repositoryMock.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
//     }
//
//     [Fact]
//     public async Task GetByIdAsync_WhenClientRequestsAnotherUsersOrder_ReturnsForbidden()
//     {
//         var orderId = Guid.NewGuid();
//         var userId = Guid.NewGuid();
//         var order = new Order
//         {
//             Id = orderId,
//             ClientId = Guid.NewGuid()
//         };
//         _repositoryMock
//             .Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//         var result = await _orderService.GetByIdAsync(orderId, userId, UserRole.Client);
//         Assert.False(result.IsSuccess);
//         Assert.Null(result.Value);
//         Assert.Equal(ResultStatus.Forbidden, result.Status);
//         _repositoryMock.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Once);
//     }
//
//     [Fact]
//     public async Task GetByIdAsync_WhenAdminRequestsOrder_ReturnsOrder()
//     {
//         var orderId = Guid.NewGuid();
//         var userId = Guid.NewGuid();
//         var order = new Order
//         {
//             Id = orderId,
//             ClientId = Guid.NewGuid()
//         };
//         _repositoryMock.Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
//             .ReturnsAsync(order);
//
//         var result = await _orderService.GetByIdAsync(orderId, userId, UserRole.Admin);
//         Assert.True(result.IsSuccess);
//         Assert.NotNull(result.Value);
//         Assert.Equal(ResultStatus.Success, result.Status);
//         _repositoryMock.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Once);
//     }
//
//     [Fact]
//     public async Task GetByIdAsync_WhenCourierRequestsAssignedOrder_ReturnsOrder()
//     {
//         var orderId = Guid.NewGuid();
//         var courierId = Guid.NewGuid();
//         var order = new Order
//         {
//             Id = orderId,
//             CourierId = courierId,
//             Status = OrderStatus.Assigned
//         };
//         _repositoryMock
//             .Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//         var result = await _orderService.GetByIdAsync(
//             orderId,
//             courierId,
//             UserRole.Courier
//         );
//         Assert.True(result.IsSuccess);
//         Assert.NotNull(result.Value);
//         Assert.Equal(ResultStatus.Success, result.Status);
//         _repositoryMock.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Once);
//     }
//
//     [Fact]
//     public async Task GetAllOrdersAsync_WhenClientRequestsOrders_ReturnsOwnOrders()
//     {
//         var userId = Guid.NewGuid();
//         List<Order> orders = new List<Order>
//         {
//             new Order
//             {
//                 Id = Guid.NewGuid(),
//                 ClientId = userId,
//             },
//             new Order
//             {
//                 Id = Guid.NewGuid(),
//                 ClientId = userId,
//             }
//         };
//         _repositoryMock
//             .Setup(x => x.GetByClientIdAsync(It.IsAny<Guid>()))
//             .ReturnsAsync(orders);
//         var result = await _orderService.GetAllOrdersAsync(userId, UserRole.Client);
//         Assert.All(result, order => Assert.Equal(userId, order.ClientId));
//         _repositoryMock.Verify(x => x.GetByClientIdAsync(It.IsAny<Guid>()), Times.Once);
//     }
//
//     [Fact]
//     public async Task GetAllOrdersAsync_WhenCourierRequestsOrders_ReturnsAssignedOrders()
//     {
//         var userId = Guid.NewGuid();
//         List<Order> orders = new List<Order>
//         {
//             new Order
//             {
//                 Id = Guid.NewGuid(),
//                 CourierId = userId,
//                 Status = OrderStatus.Assigned
//             },
//             new Order
//             {
//                 Id = Guid.NewGuid(),
//                 ClientId = userId,
//                 Status = OrderStatus.Assigned
//             }
//         };
//         _repositoryMock
//             .Setup(x => x.GetByCourierIdAsync(It.IsAny<Guid>()))
//             .ReturnsAsync(orders);
//         await _orderService.GetAllOrdersAsync(userId, UserRole.Courier);
//         _repositoryMock.Verify(x => x.GetByCourierIdAsync(userId), Times.Once);
//     }
//
//     [Fact]
//     public async Task GetAllOrdersAsync_WhenAdminRequestsOrders_ReturnsAllOrders()
//     {
//         var userId = Guid.NewGuid();
//         List<Order> orders = new List<Order>
//         {
//             new Order
//             {
//                 Id = Guid.NewGuid(),
//                 ClientId = userId,
//             },
//             new Order
//             {
//                 Id = Guid.NewGuid(),
//                 ClientId = userId,
//             }
//         };
//         _repositoryMock
//             .Setup(x => x.GetAllAsync())
//             .ReturnsAsync(orders);
//         var result = await _orderService.GetAllOrdersAsync(userId, UserRole.Admin);
//         Assert.Equal(orders.Count, result.Count);
//         Assert.Equal(
//             orders.Select(x => x.Id).OrderBy(x => x),
//             result.Select(x => x.Id).OrderBy(x => x)
//         );
//         _repositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
//     }
//
//     [Fact]
//     public async Task GetAvailableOrdersAsync_WhenOrdersExist_ReturnsAvailableOrders()
//     {
//         var userId = Guid.NewGuid();
//         List<Order> orders = new List<Order>
//         {
//             new Order
//             {
//                 Id = Guid.NewGuid(),
//                 CourierId = null,
//                 Status = OrderStatus.Created
//             },
//             new Order
//             {
//                 Id = Guid.NewGuid(),
//                 CourierId = userId,
//             }
//         };
//         _repositoryMock
//             .Setup(x => x.GetAvailableAsync())
//             .ReturnsAsync(orders);
//         var result = await _orderService.GetAvailableOrdersAsync();
//         Assert.Equal(orders.Count, result.Count);
//         Assert.Equal(
//             orders.Select(x => x.Id).OrderBy(x => x),
//             result.Select(x => x.Id).OrderBy(x => x)
//         );
//         _repositoryMock.Verify(x => x.GetAvailableAsync(), Times.Once);
//     }
//
//     [Fact]
//     public async Task TakeOrderAsync_WhenRequestIsValid_AssignsCourier()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var user = new User
//         {
//             Id = userId,
//             Role = UserRole.Courier
//         };
//         var order = new Order
//         {
//             Id = orderId,
//             Status = OrderStatus.Created
//         };
//         _repositoryMock
//             .Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
//             .ReturnsAsync(order);
//         _userRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
//             .ReturnsAsync(user);
//         var result = await _orderService.TakeOrderAsync(orderId, userId);
//         Assert.Equal(ResultStatus.Success, result.Status);
//         Assert.NotNull(result.Value);
//         Assert.Equal(OrderStatus.Assigned, result.Value.Status);
//         _repositoryMock.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Once);
//         _userRepository.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Once);
//         _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
//     }
//
//     [Fact]
//     public async Task TakeOrderAsync_WhenOrderDoesNotExist_ReturnsNotFound()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var user = new User
//         {
//             Id = userId,
//             Role = UserRole.Courier
//         };
//         _repositoryMock
//             .Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
//             .ReturnsAsync((Order?)null);
//         _userRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
//             .ReturnsAsync(user);
//         var result = await _orderService.TakeOrderAsync(orderId, userId);
//         Assert.Equal(ResultStatus.NotFound, result.Status);
//         _repositoryMock.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Once);
//         _userRepository.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
//     }
//
//     [Fact]
//     public async Task TakeOrderAsync_WhenUserIsNotCourier_ReturnsForbidden()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var order = new Order
//         {
//             Id = orderId,
//             Status = OrderStatus.Created
//         };
//         var user = new User
//         {
//             Id = userId,
//             Role = UserRole.Client
//         };
//         _repositoryMock.Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
//             .ReturnsAsync(order);
//         _userRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
//             .ReturnsAsync(user);
//         var result = await _orderService.TakeOrderAsync(orderId, userId);
//         Assert.Equal(ResultStatus.Forbidden, result.Status);
//         _repositoryMock.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Once);
//         _userRepository.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Once);
//     }
//
//     [Fact]
//     public async Task TakeOrderAsync_WhenOrderIsNotCreated_ReturnsConflict()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var order = new Order
//         {
//             Id = orderId,
//             Status = OrderStatus.PickedUp
//         };
//         var user = new User
//         {
//             Id = userId,
//             Role = UserRole.Courier
//         };
//         _repositoryMock.Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
//             .ReturnsAsync(order);
//         _userRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
//             .ReturnsAsync(user);
//         var result = await _orderService.TakeOrderAsync(orderId, userId);
//         Assert.Equal(ResultStatus.Conflict, result.Status);
//         _repositoryMock.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Once);
//         _userRepository.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Once);
//     }
//
//     [Fact]
//     public async Task PickupOrderAsync_WhenRequestIsValid_PicksUpOrder()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var itemId = Guid.NewGuid();
//
//         var orderItem = new OrderItem
//         {
//             Id = itemId,
//             Quantity = 5,
//             DepositPerUnit = 0.50m
//         };
//         var order = new Order
//         {
//             Id = orderId,
//             Status = OrderStatus.Assigned,
//             CourierId = userId,
//             OrderItems = new List<OrderItem> { orderItem }
//         };
//         var user = new User
//         {
//             Id = userId,
//             Role = UserRole.Courier
//         };
//
//
//         var request = new PickupOrderRequest(
//             new Dictionary<Guid, PickupOrderItemRequest>
//             {
//                 [itemId] = new PickupOrderItemRequest(3, 2)
//             }
//         );
//         _repositoryMock.Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//         _userRepository.Setup(x => x.GetByIdAsync(userId))
//             .ReturnsAsync(user);
//         var result = await _orderService.PickupOrderAsync(orderId, userId, request);
//         Assert.Equal(ResultStatus.Success, result.Status);
//         Assert.NotNull(result.Value);
//
//         Assert.Equal(OrderStatus.PickedUp, order.Status);
//         Assert.NotNull(order.PickedUpAt);
//         Assert.Equal(3, result.Value.OrderItems[0].AcceptedQuantity);
//         Assert.Equal(2, result.Value.OrderItems[0].RejectedQuantity);
//
//
//         _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Once);
//     }
//
//     [Fact]
//     public async Task PickupOrderAsync_WhenOrderIsNotAssignedToCourier_ReturnsForbidden()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var itemId = Guid.NewGuid();
//
//         var orderItem = new OrderItem
//         {
//             Id = itemId,
//             Quantity = 5,
//             DepositPerUnit = 0.50m
//         };
//         var order = new Order
//         {
//             Id = orderId,
//             Status = OrderStatus.Assigned,
//             OrderItems = new List<OrderItem> { orderItem }
//         };
//         var user = new User
//         {
//             Id = userId,
//             Role = UserRole.Courier
//         };
//
//
//         var request = new PickupOrderRequest(
//             new Dictionary<Guid, PickupOrderItemRequest>
//             {
//                 [itemId] = new PickupOrderItemRequest(3, 2)
//             }
//         );
//         _repositoryMock.Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//         _userRepository.Setup(x => x.GetByIdAsync(userId))
//             .ReturnsAsync(user);
//         var result = await _orderService.PickupOrderAsync(orderId, userId, request);
//         Assert.Equal(ResultStatus.Forbidden, result.Status);
//         _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
//     }
//
//     [Fact]
//     public async Task PickupOrderAsync_WhenOrderItemIsMissing_ReturnsInvalidRequest()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var itemId = Guid.NewGuid();
//
//
//         var order = new Order
//         {
//             Id = orderId,
//             Status = OrderStatus.Assigned,
//             CourierId = userId,
//         };
//         var user = new User
//         {
//             Id = userId,
//             Role = UserRole.Courier
//         };
//
//         var request = new PickupOrderRequest(
//             new Dictionary<Guid, PickupOrderItemRequest>
//             {
//                 [itemId] = new PickupOrderItemRequest(3, 2)
//             });
//         _repositoryMock.Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//         _userRepository.Setup(x => x.GetByIdAsync(userId))
//             .ReturnsAsync(user);
//         var result = await _orderService.PickupOrderAsync(orderId, userId, request);
//         Assert.Equal(ResultStatus.InvalidRequest, result.Status);
//         _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
//     }
//
//     [Fact]
//     public async Task PickupOrderAsync_WhenOrderItemDoesNotBelongToOrder_ReturnsInvalidRequest()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var itemId = Guid.NewGuid();
//
//         var order = new Order
//         {
//             Id = orderId,
//             Status = OrderStatus.Assigned,
//             CourierId = userId,
//         };
//         var user = new User
//         {
//             Id = userId,
//             Role = UserRole.Courier
//         };
//         var request = new PickupOrderRequest(
//             new Dictionary<Guid, PickupOrderItemRequest>
//             {
//                 [itemId] = new PickupOrderItemRequest(3, 2)
//             }
//         );
//         _repositoryMock.Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//         _userRepository.Setup(x => x.GetByIdAsync(userId))
//             .ReturnsAsync(user);
//         var result = await _orderService.PickupOrderAsync(orderId, userId, request);
//         Assert.Equal(ResultStatus.InvalidRequest, result.Status);
//         _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
//         Assert.Equal(OrderStatus.Assigned, order.Status);
//     }
//
//     [Theory]
//     [InlineData(-1, 2)]
//     [InlineData(1, -2)]
//     public async Task PickupOrderAsync_WhenAcceptedOrRejectedQuantityIsNegative_ReturnsInvalidRequest(
//         int acceptedQuantity,
//         int rejectedQuantity)
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var itemId = Guid.NewGuid();
//
//         var orderItem = new OrderItem
//         {
//             Id = itemId,
//             Quantity = 5,
//             DepositPerUnit = 0.50m
//         };
//         var order = new Order
//         {
//             Id = orderId,
//             Status = OrderStatus.Assigned,
//             CourierId = userId,
//             OrderItems = new List<OrderItem> { orderItem }
//         };
//         var user = new User
//         {
//             Id = userId,
//             Role = UserRole.Courier
//         };
//
//
//         var request = new PickupOrderRequest(
//             new Dictionary<Guid, PickupOrderItemRequest>
//             {
//                 [itemId] = new PickupOrderItemRequest(acceptedQuantity, rejectedQuantity)
//             }
//         );
//         _repositoryMock.Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//         _userRepository.Setup(x => x.GetByIdAsync(userId))
//             .ReturnsAsync(user);
//         var result = await _orderService.PickupOrderAsync(orderId, userId, request);
//         Assert.Equal(ResultStatus.InvalidRequest, result.Status);
//         Assert.Equal(OrderStatus.Assigned, order.Status);
//
//
//         _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
//     }
//
//     [Fact]
//     public async Task PickupOrderAsync_WhenQuantityExceedsOrderedQuantity_ReturnsInvalidRequest()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var itemId = Guid.NewGuid();
//
//         var orderItem = new OrderItem
//         {
//             Id = itemId,
//             Quantity = 5,
//             DepositPerUnit = 0.50m
//         };
//         var order = new Order
//         {
//             Id = orderId,
//             Status = OrderStatus.Assigned,
//             CourierId = userId,
//             OrderItems = new List<OrderItem> { orderItem }
//         };
//         var user = new User
//         {
//             Id = userId,
//             Role = UserRole.Courier
//         };
//
//
//         var request = new PickupOrderRequest(
//             new Dictionary<Guid, PickupOrderItemRequest>
//             {
//                 [itemId] = new PickupOrderItemRequest(3, 3)
//             }
//         );
//         _repositoryMock.Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//         _userRepository.Setup(x => x.GetByIdAsync(userId))
//             .ReturnsAsync(user);
//         var result = await _orderService.PickupOrderAsync(orderId, userId, request);
//         Assert.Equal(ResultStatus.InvalidRequest, result.Status);
//         _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
//         Assert.Equal(OrderStatus.Assigned, order.Status);
//     }
//
//     [Fact]
//     public async Task PickupOrderAsync_WhenOrderIsNotAssigned_ReturnsConflict()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var order = new Order
//         {
//             Id = orderId,
//             Status = OrderStatus.Created,
//             CourierId = userId,
//         };
//         var user = new User
//         {
//             Id = userId,
//             Role = UserRole.Courier
//         };
//         var request = new PickupOrderRequest(new Dictionary<Guid, PickupOrderItemRequest>());
//         _repositoryMock.Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//         _userRepository.Setup(x => x.GetByIdAsync(userId))
//             .ReturnsAsync(user);
//         var result = await _orderService.PickupOrderAsync(orderId, userId, request);
//         Assert.Equal(ResultStatus.Conflict, result.Status);
//         _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
//     }
//
//
//     [Fact]
//     public async Task CompleteOrderAsync_WhenRequestIsValid_CompletesOrder()
//     {
//         var courierId = Guid.NewGuid();
//         var clientId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//
//         var order = new Order
//         {
//             Id = orderId,
//             ClientId = clientId,
//             CourierId = courierId,
//             Status = OrderStatus.PickedUp,
//             TariffFee = 10m,
//
//             OrderItems = new List<OrderItem>
//             {
//                 new OrderItem
//                 {
//                     Id = Guid.NewGuid(),
//                     Quantity = 20,
//                     DepositPerUnit = 0.50m,
//                     AcceptedQuantity = 20,
//                     RejectedQuantity = 0
//                 }
//             },
//
//             LedgerEntries = new List<LedgerEntry>()
//         };
//
//         var courier = new User
//         {
//             Id = courierId,
//             Role = UserRole.Courier
//         };
//
//         _repositoryMock
//             .Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//
//         _userRepository
//             .Setup(x => x.GetByIdAsync(courierId))
//             .ReturnsAsync(courier);
//
//         // Act
//         var result = await _orderService.CompleteOrderAsync(
//             orderId,
//             courierId
//         );
//
//         Assert.True(result.IsSuccess);
//         Assert.NotNull(result.Value);
//
//         Assert.Equal(OrderStatus.Completed, order.Status);
//         Assert.NotNull(order.CompletedAt);
//
//         Assert.Equal(10.00m, order.DepositAmount);
//         Assert.Equal(10.00m, order.PickupFee);
//         Assert.Equal(7.80m, order.CourierEarnings);
//         Assert.Equal(2.20m, order.PlatformFee);
//
//         Assert.Equal(5, order.LedgerEntries.Count);
//
//         Assert.Contains(order.LedgerEntries,
//             x => x.EntryType == LedgerEntryType.DepositReturn
//                  && x.Amount == 10.00m
//                  && x.UserId == clientId);
//
//         Assert.Contains(order.LedgerEntries,
//             x => x.EntryType == LedgerEntryType.CourierPayment
//                  && x.Amount == 7.80m
//                  && x.UserId == courierId);
//
//         Assert.Contains(order.LedgerEntries,
//             x => x.EntryType == LedgerEntryType.PickupFee
//                  && x.Amount == -10.00m
//                  && x.UserId == clientId);
//
//         Assert.Contains(order.LedgerEntries,
//             x => x.EntryType == LedgerEntryType.CourierDepositCollected
//                  && x.Amount == -10.00m
//                  && x.UserId == courierId);
//
//         Assert.Contains(order.LedgerEntries,
//             x => x.EntryType == LedgerEntryType.PlatformFee
//                  && x.Amount == 2.20m
//                  && x.UserId == null);
//
//         _repositoryMock.Verify(
//             x => x.SaveChangesAsync(),
//             Times.Once
//         );
//     }
//
//     [Fact]
//     public async Task CompleteOrderAsync_WhenOrderDoesNotExist_ReturnsNotFound()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         _repositoryMock.Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync((Order?)null);
//         var result = await _orderService.CompleteOrderAsync(orderId, userId);
//         Assert.Equal(ResultStatus.NotFound, result.Status);
//         _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
//         _userRepository.Verify(
//             x => x.GetByIdAsync(userId),
//             Times.Never);
//     }
//
//     [Fact]
//     public async Task CompleteOrderAsync_WhenOrderIsNotPickedUp_ReturnsConflict()
//     {
//         var courierId = Guid.NewGuid();
//         var clientId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//
//         var order = new Order
//         {
//             Id = orderId,
//             ClientId = clientId,
//             CourierId = courierId,
//             Status = OrderStatus.Assigned,
//             TariffFee = 10m,
//
//             OrderItems = new List<OrderItem>
//             {
//                 new OrderItem
//                 {
//                     Id = Guid.NewGuid(),
//                     Quantity = 20,
//                     DepositPerUnit = 0.50m,
//                     AcceptedQuantity = 20,
//                     RejectedQuantity = 0
//                 }
//             },
//
//             LedgerEntries = new List<LedgerEntry>()
//         };
//
//         var courier = new User
//         {
//             Id = courierId,
//             Role = UserRole.Courier
//         };
//
//         _repositoryMock
//             .Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//
//         _userRepository
//             .Setup(x => x.GetByIdAsync(courierId))
//             .ReturnsAsync(courier);
//         var result = await _orderService.CompleteOrderAsync(orderId, courierId);
//         Assert.Equal(ResultStatus.Conflict, result.Status);
//         Assert.Equal(OrderStatus.Assigned, order.Status);
//         Assert.Empty(order.LedgerEntries);
//         _repositoryMock.Verify(
//             x => x.SaveChangesAsync(),
//             Times.Never);
//     }
//
//     [Fact]
//     public async Task CompleteOrderAsync_WhenOrderBelongsToAnotherCourier_ReturnsForbidden()
//     {
//         var courierId = Guid.NewGuid();
//         var clientId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//
//         var order = new Order
//         {
//             Id = orderId,
//             ClientId = clientId,
//             CourierId = Guid.NewGuid(),
//             Status = OrderStatus.PickedUp,
//             TariffFee = 10m,
//
//             OrderItems = new List<OrderItem>
//             {
//                 new OrderItem
//                 {
//                     Id = Guid.NewGuid(),
//                     Quantity = 20,
//                     DepositPerUnit = 0.50m,
//                     AcceptedQuantity = 20,
//                     RejectedQuantity = 0
//                 }
//             },
//
//             LedgerEntries = new List<LedgerEntry>()
//         };
//
//         var courier = new User
//         {
//             Id = courierId,
//             Role = UserRole.Courier
//         };
//
//         _repositoryMock
//             .Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//
//         _userRepository
//             .Setup(x => x.GetByIdAsync(courierId))
//             .ReturnsAsync(courier);
//         var result = await _orderService.CompleteOrderAsync(orderId, courierId);
//         Assert.Equal(ResultStatus.Forbidden, result.Status);
//         Assert.Equal(OrderStatus.PickedUp, order.Status);
//         Assert.Empty(order.LedgerEntries);
//         _repositoryMock.Verify(
//             x => x.SaveChangesAsync(),
//             Times.Never);
//     }
//
//     [Theory]
//     [InlineData(null, 2)]
//     [InlineData(2, null)]
//     public async Task CompleteOrderAsync_WhenAcceptedOrRejectedQuantityIsMissing_ReturnsInvalidRequest(
//         int? acceptedQuantity, int? rejectedQuantity)
//     {
//         var courierId = Guid.NewGuid();
//         var clientId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//
//         var order = new Order
//         {
//             Id = orderId,
//             ClientId = clientId,
//             CourierId = courierId,
//             Status = OrderStatus.PickedUp,
//             TariffFee = 10m,
//
//             OrderItems = new List<OrderItem>
//             {
//                 new OrderItem
//                 {
//                     Id = Guid.NewGuid(),
//                     Quantity = 20,
//                     DepositPerUnit = 0.50m,
//                     AcceptedQuantity = acceptedQuantity,
//                     RejectedQuantity = rejectedQuantity
//                 }
//             },
//
//             LedgerEntries = new List<LedgerEntry>()
//         };
//
//         var courier = new User
//         {
//             Id = courierId,
//             Role = UserRole.Courier
//         };
//
//         _repositoryMock
//             .Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//
//         _userRepository
//             .Setup(x => x.GetByIdAsync(courierId))
//             .ReturnsAsync(courier);
//         var result = await _orderService.CompleteOrderAsync(orderId, courierId);
//         Assert.Equal(ResultStatus.InvalidRequest, result.Status);
//         Assert.Equal(OrderStatus.PickedUp, order.Status);
//         Assert.Null(order.CompletedAt);
//         Assert.Empty(order.LedgerEntries);
//         _repositoryMock.Verify(
//             x => x.SaveChangesAsync(),
//             Times.Never);
//     }
//
//     [Fact]
//     public async Task CompleteOrderAsync_WhenOrderHasNoItems_ReturnsInvalidRequest()
//     {
//         var courierId = Guid.NewGuid();
//         var clientId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//
//         var order = new Order
//         {
//             Id = orderId,
//             ClientId = clientId,
//             CourierId = courierId,
//             Status = OrderStatus.PickedUp,
//             TariffFee = 10m,
//             LedgerEntries = new List<LedgerEntry>(),
//             OrderItems = new List<OrderItem>(),
//         };
//
//         var courier = new User
//         {
//             Id = courierId,
//             Role = UserRole.Courier
//         };
//
//         _repositoryMock
//             .Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//
//         _userRepository
//             .Setup(x => x.GetByIdAsync(courierId))
//             .ReturnsAsync(courier);
//         var result = await _orderService.CompleteOrderAsync(orderId, courierId);
//         Assert.Equal(ResultStatus.InvalidRequest, result.Status);
//         Assert.Equal(OrderStatus.PickedUp, order.Status);
//         Assert.Null(order.CompletedAt);
//         Assert.Empty(order.LedgerEntries);
//         _repositoryMock.Verify(
//             x => x.SaveChangesAsync(),
//             Times.Never);
//     }
//
//     [Fact]
//     public async Task CompleteOrderAsync_WhenTariffFeeIsMissing_ReturnsInvalidRequest()
//     {
//         var courierId = Guid.NewGuid();
//         var clientId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//
//         var order = new Order
//         {
//             Id = orderId,
//             ClientId = clientId,
//             CourierId = courierId,
//             Status = OrderStatus.PickedUp,
//             TariffFee = null,
//             LedgerEntries = new List<LedgerEntry>(),
//             OrderItems = new List<OrderItem>
//             {
//                 new OrderItem
//                 {
//                     Id = Guid.NewGuid(),
//                     Quantity = 20,
//                     DepositPerUnit = 0.50m,
//                     AcceptedQuantity = 20,
//                     RejectedQuantity = 0
//                 }
//             },
//         };
//
//         var courier = new User
//         {
//             Id = courierId,
//             Role = UserRole.Courier
//         };
//
//         _repositoryMock
//             .Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//
//         _userRepository
//             .Setup(x => x.GetByIdAsync(courierId))
//             .ReturnsAsync(courier);
//         var result = await _orderService.CompleteOrderAsync(orderId, courierId);
//         Assert.Equal(ResultStatus.InvalidRequest, result.Status);
//         Assert.Equal(OrderStatus.PickedUp, order.Status);
//         Assert.Null(order.CompletedAt);
//         Assert.Empty(order.LedgerEntries);
//         Assert.Null(order.DepositAmount);
//         Assert.Null(order.PickupFee);
//         Assert.Null(order.CourierEarnings);
//         _repositoryMock.Verify(
//             x => x.SaveChangesAsync(),
//             Times.Never);
//     }
//
//     [Fact]
//     public async Task CompleteOrderAsync_WhenCourierEarningsExceedPickupFee_ReturnsInvalidRequest()
//     {
//         var courierId = Guid.NewGuid();
//         var clientId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//
//         var order = new Order
//         {
//             Id = orderId,
//             ClientId = clientId,
//             CourierId = courierId,
//             Status = OrderStatus.PickedUp,
//             TariffFee = 2m,
//             LedgerEntries = new List<LedgerEntry>(),
//             OrderItems = new List<OrderItem>
//             {
//                 new OrderItem
//                 {
//                     Id = Guid.NewGuid(),
//                     Quantity = 5,
//                     DepositPerUnit = 0.50m,
//                     AcceptedQuantity = 5,
//                     RejectedQuantity = 0
//                 }
//             },
//         };
//
//         var courier = new User
//         {
//             Id = courierId,
//             Role = UserRole.Courier
//         };
//
//         _repositoryMock
//             .Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//
//         _userRepository
//             .Setup(x => x.GetByIdAsync(courierId))
//             .ReturnsAsync(courier);
//         var result = await _orderService.CompleteOrderAsync(orderId, courierId);
//         Assert.Equal(ResultStatus.InvalidRequest, result.Status);
//         Assert.Equal(OrderStatus.PickedUp, order.Status);
//         Assert.Null(order.CompletedAt);
//         Assert.Empty(order.LedgerEntries);
//         _repositoryMock.Verify(
//             x => x.SaveChangesAsync(),
//             Times.Never);
//     }
//
//     [Fact]
//     public async Task CompleteOrderAsync_WhenCourierEarningsEqualPickupFee_CompletesOrder()
//     {
//         var courierId = Guid.NewGuid();
//         var clientId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//
//         var order = new Order
//         {
//             Id = orderId,
//             ClientId = clientId,
//             CourierId = courierId,
//             Status = OrderStatus.PickedUp,
//             TariffFee = 8.0m,
//             LedgerEntries = new List<LedgerEntry>(),
//             OrderItems = new List<OrderItem>
//             {
//                 new OrderItem
//                 {
//                     Id = Guid.NewGuid(),
//                     Quantity = 25,
//                     DepositPerUnit = 0.50m,
//                     AcceptedQuantity = 25,
//                     RejectedQuantity = 0
//                 }
//             },
//         };
//
//         var courier = new User
//         {
//             Id = courierId,
//             Role = UserRole.Courier
//         };
//
//         _repositoryMock
//             .Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//
//         _userRepository
//             .Setup(x => x.GetByIdAsync(courierId))
//             .ReturnsAsync(courier);
//         var result = await _orderService.CompleteOrderAsync(orderId, courierId);
//         Assert.Equal(ResultStatus.Success, result.Status);
//         Assert.Equal(OrderStatus.Completed, order.Status);
//         Assert.Equal(12.50m, order.DepositAmount);
//         Assert.Equal(8.00m, order.PickupFee);
//         Assert.Equal(8.00m, order.CourierEarnings);
//         Assert.Equal(0.00m, order.PlatformFee);
//         Assert.Equal(5, order.LedgerEntries.Count);
//         _repositoryMock.Verify(
//             x => x.SaveChangesAsync(),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task TakeOrderAsync_WhenOrderIdIsEmpty_ReturnsInvalidRequest()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.Empty;
//         var order = new Order
//         {
//             Id = orderId,
//             Status = OrderStatus.Created
//         };
//         var result = await _orderService.TakeOrderAsync(orderId, userId);
//         Assert.Equal(ResultStatus.InvalidRequest, result.Status);
//         Assert.Equal(OrderStatus.Created, order.Status);
//         _repositoryMock.Verify(
//             x => x.SaveChangesAsync(),
//             Times.Never);
//     }
//
//     [Fact]
//     public async Task TakeOrderAsync_WhenUserIdIsEmpty_ReturnsInvalidRequest()
//     {
//         var userId = Guid.Empty;
//         var orderId = Guid.NewGuid();
//
//         var order = new Order
//         {
//             Id = orderId,
//             Status = OrderStatus.Created
//         };
//         var result = await _orderService.TakeOrderAsync(orderId, userId);
//         Assert.Equal(ResultStatus.InvalidRequest, result.Status);
//         Assert.Equal(OrderStatus.Created, order.Status);
//         _repositoryMock.Verify(
//             x => x.SaveChangesAsync(),
//             Times.Never);
//         _repositoryMock.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
//         _userRepository.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
//     }
//
//     [Fact]
//     public async Task PickupOrderAsync_UserNotFound_ReturnsNotFound()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//
//         var order = new Order
//         {
//             Id = orderId,
//             Status = OrderStatus.Assigned,
//         };
//         _repositoryMock
//             .Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//         _userRepository
//             .Setup(x => x.GetByIdAsync(userId))
//             .ReturnsAsync((User?)null);
//         var request = new PickupOrderRequest(new Dictionary<Guid, PickupOrderItemRequest>());
//         var result = await _orderService.PickupOrderAsync(orderId, userId, request);
//         Assert.Equal(ResultStatus.NotFound, result.Status);
//         Assert.Equal(OrderStatus.Assigned, order.Status);
//         _repositoryMock.Verify(
//             x => x.SaveChangesAsync(),
//             Times.Never);
//     }
//
//     [Fact]
//     public async Task PickupOrder_UserRoleIsNotACourier_ReturnsForbidden()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var user = new User
//         {
//             Id = userId,
//             Role = UserRole.Client
//         };
//         var order = new Order
//         {
//             Id = orderId,
//             Status = OrderStatus.Assigned,
//         };
//         _repositoryMock
//             .Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//         _userRepository
//             .Setup(x => x.GetByIdAsync(userId))
//             .ReturnsAsync(user);
//         var request = new PickupOrderRequest(new Dictionary<Guid, PickupOrderItemRequest>());
//         var result = await _orderService.PickupOrderAsync(orderId, userId, request);
//         Assert.Equal(ResultStatus.Forbidden, result.Status);
//         Assert.Equal(OrderStatus.Assigned, order.Status);
//         _repositoryMock.Verify(
//             x => x.SaveChangesAsync(),
//             Times.Never);
//     }
//
//     [Fact]
//     public async Task CompleteOrder_UserRoleIsNotACourier_ReturnsForbidden()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var user = new User
//         {
//             Id = userId,
//             Role = UserRole.Client
//         };
//         var order = new Order
//         {
//             Id = orderId,
//             Status = OrderStatus.Assigned,
//         };
//         _repositoryMock
//             .Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//         _userRepository
//             .Setup(x => x.GetByIdAsync(userId))
//             .ReturnsAsync(user);
//         var result = await _orderService.CompleteOrderAsync(orderId, userId);
//         Assert.Equal(ResultStatus.Forbidden, result.Status);
//         Assert.Equal(OrderStatus.Assigned, order.Status);
//         _repositoryMock.Verify(
//             x => x.SaveChangesAsync(),
//             Times.Never);
//     }
//
//     [Fact]
//     public async Task CompleteOrder_UserIsNotFound_ReturnsNotFound()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var order = new Order
//         {
//             Id = orderId,
//             Status = OrderStatus.Assigned,
//         };
//         _repositoryMock
//             .Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//         _userRepository
//             .Setup(x => x.GetByIdAsync(userId))
//             .ReturnsAsync((User?)null);
//         var result = await _orderService.CompleteOrderAsync(orderId, userId);
//         Assert.Equal(ResultStatus.NotFound, result.Status);
//         Assert.Equal(OrderStatus.Assigned, order.Status);
//         _repositoryMock.Verify(
//             x => x.SaveChangesAsync(),
//             Times.Never);
//     }
//
//     [Fact]
//     public async Task CompleteOrderAsync_WhenNotAllItemsAreProcessed_ReturnsInvalidRequest()
//     {
//         var courierId = Guid.NewGuid();
//         var clientId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//
//         var order = new Order
//         {
//             Id = orderId,
//             ClientId = clientId,
//             CourierId = courierId,
//             Status = OrderStatus.PickedUp,
//             TariffFee = 10m,
//
//             OrderItems = new List<OrderItem>
//             {
//                 new OrderItem
//                 {
//                     Id = Guid.NewGuid(),
//                     PackagingType = PackagingType.MetalCan,
//                     Quantity = 20,
//                     DepositPerUnit = 0.50m,
//                     AcceptedQuantity = 5,
//                     RejectedQuantity = 5
//                 },
//                 new OrderItem
//                 {
//                     Id = Guid.NewGuid(),
//                     PackagingType = PackagingType.PlasticBottle,
//                     Quantity = 20,
//                     DepositPerUnit = 0.50m,
//                     AcceptedQuantity = 10,
//                     RejectedQuantity = 3
//                 },
//                 new OrderItem
//                 {
//                     Id = Guid.NewGuid(),
//                     PackagingType = PackagingType.ReusableGlassBottle,
//                     Quantity = 3,
//                     DepositPerUnit = 1.0m,
//                     AcceptedQuantity = null,
//                     RejectedQuantity = null,
//                 }
//             },
//
//             LedgerEntries = new List<LedgerEntry>()
//         };
//
//         var courier = new User
//         {
//             Id = courierId,
//             Role = UserRole.Courier
//         };
//         _userRepository
//             .Setup(x => x.GetByIdAsync(courierId))
//             .ReturnsAsync(courier);
//         _repositoryMock
//             .Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//         var result = await _orderService.CompleteOrderAsync(
//             orderId,
//             courierId
//         );
//         Assert.False(result.IsSuccess);
//         Assert.Equal(ResultStatus.InvalidRequest, result.Status);
//         Assert.Equal(OrderStatus.PickedUp, order.Status);
//         _repositoryMock.Verify(
//             x => x.SaveChangesAsync(),
//             Times.Never);
//         _userRepository.Verify(
//             x => x.GetByIdAsync(courierId),
//             Times.Once);
//         _repositoryMock.Verify(
//             x => x.GetByIdAsync(orderId), Times.Once);
//     }
//
//     [Fact]
//     public async Task CompleteAsync_WhenCourierEarningsExceedPickupFee_ReturnsInvalidRequest()
//     {
//         var courierId = Guid.NewGuid();
//         var clientId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//
//         var order = new Order
//         {
//             Id = orderId,
//             ClientId = clientId,
//             CourierId = courierId,
//             Status = OrderStatus.PickedUp,
//             TariffFee = 2.0m,
//             CourierEarnings = 20,
//             PickupFee = 2.0m,
//
//             OrderItems = new List<OrderItem>
//             {
//                 new OrderItem
//                 {
//                     Id = Guid.NewGuid(),
//                     PackagingType = PackagingType.MetalCan,
//                     Quantity = 20,
//                     DepositPerUnit = 0.50m,
//                     AcceptedQuantity = 5,
//                     RejectedQuantity = 5
//                 },
//                 new OrderItem
//                 {
//                     Id = Guid.NewGuid(),
//                     PackagingType = PackagingType.PlasticBottle,
//                     Quantity = 3,
//                     DepositPerUnit = 0.50m,
//                     AcceptedQuantity = 10,
//                     RejectedQuantity = 3
//                 },
//                 new OrderItem
//                 {
//                     Id = Guid.NewGuid(),
//                     PackagingType = PackagingType.ReusableGlassBottle,
//                     Quantity = 3,
//                     DepositPerUnit = 1.0m,
//                     AcceptedQuantity = 5,
//                     RejectedQuantity = 0,
//                 }
//             },
//
//             LedgerEntries = new List<LedgerEntry>()
//         };
//
//         var courier = new User
//         {
//             Id = courierId,
//             Role = UserRole.Courier,
//         };
//         _userRepository
//             .Setup(x => x.GetByIdAsync(courierId))
//             .ReturnsAsync(courier);
//         _repositoryMock
//             .Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//         var result = await _orderService.CompleteOrderAsync(
//             orderId,
//             courierId);
//         Assert.False(result.IsSuccess);
//         Assert.Equal(ResultStatus.InvalidRequest, result.Status);
//         Assert.Equal(OrderStatus.PickedUp, order.Status);
//         _repositoryMock.Verify(
//             x => x.SaveChangesAsync(),
//             Times.Never);
//         _userRepository.Verify(
//             x => x.GetByIdAsync(courierId),
//             Times.Once);
//         _repositoryMock.Verify(
//             x => x.GetByIdAsync(orderId), Times.Once);
//     }
//
//     [Fact]
//     public async Task TakeOrderAsync_WhenOrderIsAlreadyAssigned_ReturnsConflict()
//     {
//         var courierId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var order = new Order
//         {
//             Id = orderId,
//             ClientId = courierId,
//             Status = OrderStatus.Assigned,
//         };
//         var courier = new User
//         {
//             Id = courierId,
//             Role = UserRole.Courier
//         };
//         _userRepository
//             .Setup(x => x.GetByIdAsync(courierId))
//             .ReturnsAsync(courier);
//         _repositoryMock
//             .Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//         var result = await _orderService.TakeOrderAsync(
//             orderId,
//             courierId);
//         Assert.False(result.IsSuccess);
//         Assert.Equal(ResultStatus.Conflict, result.Status);
//         Assert.Equal(OrderStatus.Assigned, order.Status);
//         _repositoryMock.Verify(
//             x => x.SaveChangesAsync(),
//             Times.Never);
//         _userRepository.Verify(
//             x => x.GetByIdAsync(courierId),
//             Times.Once);
//         _repositoryMock.Verify(
//             x => x.GetByIdAsync(orderId), Times.Once);
//     }
//
//     [Fact]
//     public async Task TakeOrderAsync_WhenOrderIsCompleted_ReturnsConflict()
//     {
//         var courierId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var order = new Order
//         {
//             Id = orderId,
//             ClientId = courierId,
//             Status = OrderStatus.Completed,
//         };
//         var courier = new User
//         {
//             Id = courierId,
//             Role = UserRole.Courier
//         };
//         _userRepository
//             .Setup(x => x.GetByIdAsync(courierId))
//             .ReturnsAsync(courier);
//         _repositoryMock
//             .Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//         var result = await _orderService.TakeOrderAsync(
//             orderId,
//             courierId);
//         Assert.False(result.IsSuccess);
//         Assert.Equal(ResultStatus.Conflict, result.Status);
//         Assert.Equal(OrderStatus.Completed, order.Status);
//         _repositoryMock.Verify(
//             x => x.SaveChangesAsync(),
//             Times.Never);
//         _userRepository.Verify(
//             x => x.GetByIdAsync(courierId),
//             Times.Once);
//         _repositoryMock.Verify(
//             x => x.GetByIdAsync(orderId), Times.Once);
//     }
//
//     [Theory]
//     [InlineData(45, 30, 15)]
//     [InlineData(30, 20, 10)]
//     public async Task PickupOrderAsync_WhenAcceptedAndRejectedExceedQuantity_ReturnsInvalidRequest(int acceptedQuantity,
//         int rejectedQuantity, int quantity)
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var itemId = Guid.NewGuid();
//
//         var orderItem = new OrderItem
//         {
//             Id = itemId,
//             Quantity = quantity,
//             DepositPerUnit = 0.50m
//         };
//         var order = new Order
//         {
//             Id = orderId,
//             Status = OrderStatus.Assigned,
//             CourierId = userId,
//             OrderItems = new List<OrderItem> { orderItem }
//         };
//         var user = new User
//         {
//             Id = userId,
//             Role = UserRole.Courier
//         };
//
//
//         var request = new PickupOrderRequest(
//             new Dictionary<Guid, PickupOrderItemRequest>
//             {
//                 [itemId] = new PickupOrderItemRequest(acceptedQuantity, rejectedQuantity)
//             }
//         );
//         _repositoryMock.Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//         _userRepository.Setup(x => x.GetByIdAsync(userId))
//             .ReturnsAsync(user);
//         var result = await _orderService.PickupOrderAsync(orderId, userId, request);
//         Assert.Equal(ResultStatus.InvalidRequest, result.Status);
//         Assert.Equal(OrderStatus.Assigned, order.Status);
//
//
//         _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
//     }
//
//     [Fact]
//     public async Task PickupOrderAsync_WhenItemValueIsNull_ReturnsInvalidRequest()
//     { var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var itemId = Guid.NewGuid();
//
//         var orderItem = new OrderItem
//         {
//             Id = itemId,
//         };
//         var order = new Order
//         {
//             Id = orderId,
//             Status = OrderStatus.Assigned,
//             CourierId = userId,
//             OrderItems = new List<OrderItem> { orderItem }
//         };
//         var user = new User
//         {
//             Id = userId,
//             Role = UserRole.Courier
//         };
//
//
//         var request = new PickupOrderRequest(
//             new Dictionary<Guid, PickupOrderItemRequest>
//             {
//                 [itemId] = null!
//             }
//         );
//         _repositoryMock.Setup(x => x.GetByIdAsync(orderId))
//             .ReturnsAsync(order);
//         _userRepository.Setup(x => x.GetByIdAsync(userId))
//             .ReturnsAsync(user);
//         var result = await _orderService.PickupOrderAsync(orderId, userId, request);
//         Assert.Equal(ResultStatus.InvalidRequest, result.Status);
//         Assert.Equal(OrderStatus.Assigned, order.Status);
//         _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
//         _userRepository.Verify(
//             x => x.GetByIdAsync(userId),
//             Times.Once);
//
//         _repositoryMock.Verify(
//             x => x.SaveChangesAsync(),
//             Times.Never);
//     }
//
//     [Fact]
//     public async Task CreateAsync_WhenQuantityIsZero_ReturnsInvalidRequest()
//     {
//         var tariffId = Guid.NewGuid();
//         var clientId = Guid.NewGuid();
//         var order = new CreateOrderRequest(tariffId, "street", "city", "02-672", "notes",
//             new List<CreateOrderItemRequest>
//             {
//                 new CreateOrderItemRequest(PackagingType.MetalCan, 0)
//             });
//         _tariffRepository.Setup(x => x.GetByIdAsync(tariffId))
//             .ReturnsAsync(new Tariff
//             {
//                 Id = tariffId,
//                 MinimumItems = 1
//             });
//         var result = await _orderService.CreateAsync(order, clientId);
//         Assert.Equal(ResultStatus.InvalidRequest, result.Status);
//         _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
//     }
//
//     [Fact]
//     public async Task CreateAsync_WhenQuantityIsNegative_ReturnsInvalidRequest()
//     {
//         var tariffId = Guid.NewGuid();
//         var clientId = Guid.NewGuid();
//         var order = new CreateOrderRequest(tariffId, "street", "city", "02-672", "notes",
//             new List<CreateOrderItemRequest>
//             {
//                 new CreateOrderItemRequest(PackagingType.MetalCan, -1)
//             });
//         _tariffRepository.Setup(x => x.GetByIdAsync(tariffId))
//             .ReturnsAsync(new Tariff
//             {
//                 Id = tariffId,
//                 MinimumItems = 1
//             });
//         var result = await _orderService.CreateAsync(order, clientId);
//         Assert.Equal(ResultStatus.InvalidRequest, result.Status);
//         _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
//     }
//
//     [Fact]
//     public async Task CreateAsync_WhenItemsBelowMinimum_ReturnsInvalidRequest()
//     {
//         var tariffId = Guid.NewGuid();
//         var clientId = Guid.NewGuid();
//         var order = new CreateOrderRequest(tariffId, "street", "city", "02-672", "notes",
//             new List<CreateOrderItemRequest>
//             {
//                 new CreateOrderItemRequest(PackagingType.MetalCan, 12)
//             });
//         _tariffRepository.Setup(x => x.GetByIdAsync(tariffId))
//             .ReturnsAsync(new Tariff
//             {
//                 Id = tariffId,
//                 MinimumItems = 20
//             });
//         var result = await _orderService.CreateAsync(order, clientId);
//         Assert.Equal(ResultStatus.InvalidRequest, result.Status);
//         _repositoryMock.Verify(x => x.SaveChangesAsync(), Times.Never);
//     }
// }
