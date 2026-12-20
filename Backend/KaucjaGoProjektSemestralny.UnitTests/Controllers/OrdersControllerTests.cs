// using System.Security.Claims;
// using KaucjaGoProjektSemestralny.Common.Results;
// using KaucjaGoProjektSemestralny.Controllers;
// using KaucjaGoProjektSemestralny.Dtos.Orders;
// using KaucjaGoProjektSemestralny.Enums;
// using KaucjaGoProjektSemestralny.Dtos.Pickup;
// using KaucjaGoProjektSemestralny.Interfaces;
// using Microsoft.AspNetCore.Http;
// using Microsoft.AspNetCore.Mvc;
// using Moq;
//
// namespace KaucjaGoProjektSemestralny.UnitTests.Controllers;
//
// public class OrdersControllerTests
// {
//     private readonly OrdersController _controller;
//     private readonly Mock<IOrderService> _orderService;
//
//     private void SetUser(Guid userId, UserRole userRole)
//     {
//         var claims = new List<Claim>
//         {
//             new(ClaimTypes.NameIdentifier, userId.ToString()),
//             new(ClaimTypes.Role, userRole.ToString()),
//         };
//
//         var identity = new ClaimsIdentity(claims);
//         var claimsPrincipal = new ClaimsPrincipal(identity);
//
//         _controller.ControllerContext = new ControllerContext
//         {
//             HttpContext = new DefaultHttpContext
//             {
//                 User = claimsPrincipal
//             }
//         };
//     }
//
//     private void SetUserWithInvalidRole(Guid userId)
//     {
//         var claims = new List<Claim>
//         {
//             new(ClaimTypes.NameIdentifier, userId.ToString()),
//             new(ClaimTypes.Role, "InvalidRole")
//         };
//
//         var identity = new ClaimsIdentity(claims);
//         var claimsPrincipal = new ClaimsPrincipal(identity);
//
//         _controller.ControllerContext = new ControllerContext
//         {
//             HttpContext = new DefaultHttpContext
//             {
//                 User = claimsPrincipal
//             }
//         };
//     }
//
//     private void SetUserWithInvalidId(UserRole userRole)
//     {
//         var claims = new List<Claim>
//         {
//             new(ClaimTypes.Role, userRole.ToString())
//         };
//
//         var identity = new ClaimsIdentity(claims);
//         var claimsPrincipal = new ClaimsPrincipal(identity);
//
//         _controller.ControllerContext = new ControllerContext
//         {
//             HttpContext = new DefaultHttpContext
//             {
//                 User = claimsPrincipal
//             }
//         };
//     }
//
//     public OrdersControllerTests()
//     {
//         _orderService = new Mock<IOrderService>();
//         _controller = new OrdersController(_orderService.Object);
//     }
//
//     [Fact]
//     public async Task CreateAsync_WhenRequestIsValid_ReturnsCreatedAtRoute()
//     {
//         var tariffId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var userId = Guid.NewGuid();
//         var expectedResponse = new OrderResponse(
//             orderId,
//             userId,
//             OrderStatus.Created,
//             "street",
//             "city",
//             "zipcode",
//             null,
//             null,
//             null,
//             null,
//             DateTime.UtcNow,
//             null,
//             null,
//             null,
//             new List<OrderItemResponse>(),
//             null,
//             null,
//             tariffId
//         );
//         SetUser(userId, UserRole.Client);
//         var request = new CreateOrderRequest(tariffId, "street", "city", "state", "zipcode",
//             new List<CreateOrderItemRequest>
//             {
//                 new CreateOrderItemRequest(PackagingType.MetalCan, 2)
//             });
//         _orderService
//             .Setup(x => x.CreateAsync(request, userId))
//             .ReturnsAsync(Result<OrderResponse>.Success(expectedResponse));
//         var result = await _controller.CreateAsync(request);
//         var createdResult = Assert.IsType<CreatedAtRouteResult>(result.Result);
//         Assert.Equal("GetOrderById", createdResult.RouteName);
//         Assert.NotNull(createdResult.RouteValues);
//         Assert.Equal(orderId, createdResult.RouteValues["id"]);
//         Assert.Equal(StatusCodes.Status201Created, createdResult.StatusCode);
//         var response = Assert.IsType<OrderResponse>(createdResult.Value);
//
//         Assert.Equal(expectedResponse.Id, response.Id);
//         Assert.Equal(expectedResponse.ClientId, response.ClientId);
//         Assert.Equal(expectedResponse.Status, response.Status);
//         _orderService.Verify(
//             x => x.CreateAsync(request, userId),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task CreateAsync_WhenServiceReturnsInvalidRequest_ReturnsBadRequest()
//     {
//         var tariffId = Guid.NewGuid();
//         var userId = Guid.NewGuid();
//         SetUser(userId, UserRole.Client);
//         var request = new CreateOrderRequest(tariffId, "street", "city", "state", "zipcode",
//             new List<CreateOrderItemRequest>
//             {
//                 new CreateOrderItemRequest(PackagingType.MetalCan, 2)
//             });
//         _orderService
//             .Setup(x => x.CreateAsync(request, userId))
//             .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.InvalidRequest, "Bad request"));
//         var result = await _controller.CreateAsync(request);
//         var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
//         Assert.Equal(StatusCodes.Status400BadRequest, badRequestResult.StatusCode);
//         var problem = Assert.IsType<ProblemDetails>(badRequestResult.Value);
//
//         Assert.Equal("Bad Request", problem.Title);
//         Assert.Equal("Bad request", problem.Detail);
//         _orderService.Verify(
//             x => x.CreateAsync(request, userId),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task CreateAsync_WhenServiceReturnsConflict_ReturnsConflict()
//     {
//         var tariffId = Guid.NewGuid();
//         var userId = Guid.NewGuid();
//         SetUser(userId, UserRole.Client);
//         var request = new CreateOrderRequest(tariffId, "street", "city", "state", "zipcode",
//             new List<CreateOrderItemRequest>
//             {
//                 new CreateOrderItemRequest(PackagingType.MetalCan, 2)
//             });
//         _orderService
//             .Setup(x => x.CreateAsync(request, userId))
//             .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.Conflict, "Conflict"));
//         var result = await _controller.CreateAsync(request);
//         var conflictObjectResult = Assert.IsType<ConflictObjectResult>(result.Result);
//         Assert.Equal(StatusCodes.Status409Conflict, conflictObjectResult.StatusCode);
//         var problem = Assert.IsType<ProblemDetails>(conflictObjectResult.Value);
//
//         Assert.Equal("Conflict", problem.Title);
//         Assert.Equal("Conflict", problem.Detail);
//         _orderService.Verify(
//             x => x.CreateAsync(request, userId),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task CreateAsync_WhenServiceReturnsForbidden_ReturnsForbidden()
//     {
//         var tariffId = Guid.NewGuid();
//         var userId = Guid.NewGuid();
//         SetUser(userId, UserRole.Client);
//         var request = new CreateOrderRequest(tariffId, "street", "city", "state", "zipcode",
//             new List<CreateOrderItemRequest>
//             {
//                 new CreateOrderItemRequest(PackagingType.MetalCan, 2)
//             });
//         _orderService
//             .Setup(x => x.CreateAsync(request, userId))
//             .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.Forbidden, "Forbidden"));
//         var result = await _controller.CreateAsync(request);
//         var forbidResult = Assert.IsType<ObjectResult>(result.Result);
//
//         Assert.Equal(StatusCodes.Status403Forbidden, forbidResult.StatusCode);
//
//         var problem = Assert.IsType<ProblemDetails>(forbidResult.Value);
//
//         Assert.Equal("Forbidden", problem.Title);
//         _orderService.Verify(
//             x => x.CreateAsync(request, userId),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task CreateAsync_WhenServiceReturnsNotFound_ReturnsNotFound()
//     {
//         var tariffId = Guid.NewGuid();
//         var userId = Guid.NewGuid();
//         SetUser(userId, UserRole.Client);
//         var request = new CreateOrderRequest(tariffId, "street", "city", "state", "zipcode",
//             new List<CreateOrderItemRequest>
//             {
//                 new CreateOrderItemRequest(PackagingType.MetalCan, 2)
//             });
//         _orderService
//             .Setup(x => x.CreateAsync(request, userId))
//             .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.NotFound, "Not Found"));
//         var result = await _controller.CreateAsync(request);
//         var notFoundObjectResult = Assert.IsType<NotFoundObjectResult>(result.Result);
//
//         Assert.Equal(StatusCodes.Status404NotFound, notFoundObjectResult.StatusCode);
//
//         var problem = Assert.IsType<ProblemDetails>(notFoundObjectResult.Value);
//
//         Assert.Equal("Resource not found", problem.Title);
//         _orderService.Verify(
//             x => x.CreateAsync(request, userId),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task GetAsync_WhenOrderExists_ReturnsOk()
//     {
//         var tariffId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var userId = Guid.NewGuid();
//         var expectedResponse = new OrderResponse(
//             orderId,
//             userId,
//             OrderStatus.Created,
//             "street",
//             "city",
//             "zipcode",
//             null,
//             null,
//             null,
//             null,
//             DateTime.UtcNow,
//             null,
//             null,
//             null,
//             new List<OrderItemResponse>(),
//             null,
//             null,
//             tariffId
//         );
//         SetUser(userId, UserRole.Admin);
//         _orderService
//             .Setup(x => x.GetByIdAsync(orderId, userId, UserRole.Admin))
//             .ReturnsAsync(Result<OrderResponse>.Success(expectedResponse));
//         var result = await _controller.GetAsync(orderId);
//         var okResult = Assert.IsType<OkObjectResult>(result.Result);
//         Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
//         var response = Assert.IsType<OrderResponse>(okResult.Value);
//
//         Assert.Equal(expectedResponse.Id, response.Id);
//         Assert.Equal(expectedResponse.ClientId, response.ClientId);
//         Assert.Equal(expectedResponse.Status, response.Status);
//         _orderService.Verify(
//             x => x.GetByIdAsync(orderId, userId, UserRole.Admin),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task GetAsync_WhenOrderDoesNotExist_ReturnsNotFound()
//     {
//         var orderId = Guid.NewGuid();
//         var userId = Guid.NewGuid();
//         SetUser(userId, UserRole.Admin);
//         _orderService
//             .Setup(x => x.GetByIdAsync(orderId, userId, UserRole.Admin))
//             .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.NotFound, "Not Found"));
//         var result = await _controller.GetAsync(orderId);
//         var notFoundObjectResult = Assert.IsType<NotFoundObjectResult>(result.Result);
//         Assert.Equal(StatusCodes.Status404NotFound, notFoundObjectResult.StatusCode);
//         var problem = Assert.IsType<ProblemDetails>(notFoundObjectResult.Value);
//         Assert.Equal("Resource not found", problem.Title);
//         _orderService.Verify(
//             x => x.GetByIdAsync(orderId, userId, UserRole.Admin),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task GetAsync_WhenUserIsNotAuthorized_ReturnsForbidden()
//     {
//         var orderId = Guid.NewGuid();
//         var userId = Guid.NewGuid();
//         SetUser(userId, UserRole.Client);
//         _orderService
//             .Setup(x => x.GetByIdAsync(orderId, userId, UserRole.Client))
//             .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.Forbidden, "Forbidden"));
//         var result = await _controller.GetAsync(orderId);
//         var forbidResult = Assert.IsType<ObjectResult>(result.Result);
//
//         Assert.Equal(StatusCodes.Status403Forbidden, forbidResult.StatusCode);
//
//         var problem = Assert.IsType<ProblemDetails>(forbidResult.Value);
//
//         Assert.Equal("Forbidden", problem.Title);
//         _orderService.Verify(
//             x => x.GetByIdAsync(orderId, userId, UserRole.Client),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task GetAllOrdersAsync_WhenOrdersExist_ReturnsOk()
//     {
//         var tariffId = Guid.NewGuid();
//         var orderId1 = Guid.NewGuid();
//         var orderId2 = Guid.NewGuid();
//         var userId = Guid.NewGuid();
//         List<OrderResponse> orders = new List<OrderResponse>
//         {
//             new OrderResponse(orderId1,
//                 userId,
//                 OrderStatus.Created,
//                 "street",
//                 "city",
//                 "zipcode",
//                 null,
//                 null,
//                 null,
//                 null,
//                 DateTime.UtcNow,
//                 null,
//                 null,
//                 null,
//                 new List<OrderItemResponse>(),
//                 null,
//                 null,
//                 tariffId),
//             new OrderResponse(orderId2, userId,
//                 OrderStatus.Created,
//                 "street",
//                 "city",
//                 "zipcode",
//                 null,
//                 null,
//                 null,
//                 null,
//                 DateTime.UtcNow,
//                 null,
//                 null,
//                 null,
//                 new List<OrderItemResponse>(),
//                 null,
//                 null,
//                 tariffId)
//         };
//         SetUser(userId, UserRole.Admin);
//         _orderService
//             .Setup(x => x.GetAllOrdersAsync(userId, UserRole.Admin))
//             .ReturnsAsync(orders);
//         var result = await _controller.GetAllOrdersAsync();
//         var okResult = Assert.IsType<OkObjectResult>(result.Result);
//         Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
//         var orderResponse = Assert.IsType<List<OrderResponse>>(okResult.Value);
//         Assert.Equal(orders[0].Id, orderResponse[0].Id);
//         Assert.Equal(orders[1].Id, orderResponse[1].Id);
//         _orderService.Verify(
//             x => x.GetAllOrdersAsync(userId, UserRole.Admin),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task GetAllOrdersAsync_WhenNoOrdersExist_ReturnsEmptyList()
//     {
//         var userId = Guid.NewGuid();
//         List<OrderResponse> orders = new List<OrderResponse>();
//         SetUser(userId, UserRole.Admin);
//         _orderService
//             .Setup(x => x.GetAllOrdersAsync(userId, UserRole.Admin))
//             .ReturnsAsync(orders);
//         var result = await _controller.GetAllOrdersAsync();
//         var okResult = Assert.IsType<OkObjectResult>(result.Result);
//         var orderResponse = Assert.IsType<List<OrderResponse>>(okResult.Value);
//         Assert.Empty(orderResponse);
//         _orderService.Verify(
//             x => x.GetAllOrdersAsync(userId, UserRole.Admin),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task GetAllOrdersAsync_WhenRoleClaimIsInvalid_ReturnsForbidden()
//     {
//         var userId = Guid.NewGuid();
//         SetUserWithInvalidRole(userId);
//         var result = await _controller.GetAllOrdersAsync();
//         var forbidResult = Assert.IsType<ObjectResult>(result.Result);
//         Assert.Equal(StatusCodes.Status403Forbidden, forbidResult.StatusCode);
//         _orderService.Verify(
//             x => x.GetAllOrdersAsync(
//                 It.IsAny<Guid>(),
//                 It.IsAny<UserRole>()),
//             Times.Never);
//     }
//
//     [Fact]
//     public async Task GetAllOrdersAsync_WhenUserIdClaimIsMissing_ReturnsInvalidRequest()
//     {
//         SetUserWithInvalidId(UserRole.Admin);
//         var result = await _controller.GetAllOrdersAsync();
//         var badRequestObjectResult = Assert.IsType<BadRequestObjectResult>(result.Result);
//         Assert.Equal(StatusCodes.Status400BadRequest, badRequestObjectResult.StatusCode);
//         var problem = Assert.IsType<ProblemDetails>(badRequestObjectResult.Value);
//
//         Assert.Equal("Bad Request", problem.Title);
//         _orderService.Verify(
//             x => x.GetAllOrdersAsync(
//                 It.IsAny<Guid>(),
//                 It.IsAny<UserRole>()),
//             Times.Never);
//     }
//
//     [Fact]
//     public async Task TakeOrderAsync_WhenSuccessful_ReturnsOk()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var tariffId = Guid.NewGuid();
//         var expectedOrder = new OrderResponse(orderId,
//             userId,
//             OrderStatus.Assigned,
//             "street",
//             "city",
//             "zipcode",
//             null,
//             null,
//             null,
//             null,
//             DateTime.UtcNow,
//             null,
//             null,
//             null,
//             new List<OrderItemResponse>(),
//             null,
//             null,
//             tariffId);
//         SetUser(userId, UserRole.Courier);
//         _orderService
//             .Setup(x => x.TakeOrderAsync(orderId, userId))
//             .ReturnsAsync(Result<OrderResponse>.Success(expectedOrder));
//         var result = await _controller.TakeOrderAsync(orderId);
//         var okResult = Assert.IsType<OkObjectResult>(result.Result);
//         var orderResponse = Assert.IsType<OrderResponse>(okResult.Value);
//         Assert.Equal(OrderStatus.Assigned, orderResponse.Status);
//         _orderService.Verify(
//             x => x.TakeOrderAsync(orderId, userId),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task TakeOrderAsync_WhenOrderNotFound_ReturnsNotFound()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         SetUser(userId, UserRole.Courier);
//         _orderService
//             .Setup(x => x.TakeOrderAsync(orderId, userId))
//             .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.NotFound, "Not found"));
//         var result = await _controller.TakeOrderAsync(orderId);
//         var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
//         Assert.Equal(StatusCodes.Status404NotFound, notFoundResult.StatusCode);
//         _orderService.Verify(
//             x => x.TakeOrderAsync(orderId, userId),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task TakeOrderAsync_WhenForbidden_ReturnsForbidden()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         SetUser(userId, UserRole.Client);
//         _orderService
//             .Setup(x => x.TakeOrderAsync(orderId, userId))
//             .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.Forbidden, "Forbidden"));
//         var result = await _controller.TakeOrderAsync(orderId);
//         var forbidResult = Assert.IsType<ObjectResult>(result.Result);
//
//         Assert.Equal(StatusCodes.Status403Forbidden, forbidResult.StatusCode);
//
//         var problem = Assert.IsType<ProblemDetails>(forbidResult.Value);
//
//         Assert.Equal("Forbidden", problem.Title);
//         _orderService.Verify(
//             x => x.TakeOrderAsync(orderId, userId),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task TakeOrderAsync_WhenConflict_ReturnsConflict()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         SetUser(userId, UserRole.Courier);
//         _orderService
//             .Setup(x => x.TakeOrderAsync(orderId, userId))
//             .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.Conflict, "Conflict"));
//         var result = await _controller.TakeOrderAsync(orderId);
//         var conflictResult = Assert.IsType<ConflictObjectResult>(result.Result);
//         Assert.Equal(StatusCodes.Status409Conflict, conflictResult.StatusCode);
//         var problem = Assert.IsType<ProblemDetails>(conflictResult.Value);
//         Assert.Equal("Conflict", problem.Title);
//         _orderService.Verify(
//             x => x.TakeOrderAsync(orderId, userId),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task TakeOrderAsync_WhenInvalidRequest_ReturnsBadRequest()
//     {
//         var userId = Guid.Empty;
//         var orderId = Guid.NewGuid();
//         SetUser(userId, UserRole.Courier);
//         _orderService
//             .Setup(x => x.TakeOrderAsync(orderId, userId))
//             .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.InvalidRequest, "Bad Request"));
//         var result = await _controller.TakeOrderAsync(orderId);
//         var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
//         Assert.Equal(StatusCodes.Status400BadRequest, badRequestResult.StatusCode);
//         var problem = Assert.IsType<ProblemDetails>(badRequestResult.Value);
//         Assert.Equal("Bad Request", problem.Title);
//         _orderService.Verify(
//             x => x.TakeOrderAsync(orderId, userId),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task PickupAsync_WhenSuccessful_ReturnsOk()
//     {
//         var userId = Guid.NewGuid();
//         var tariffId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         SetUser(userId, UserRole.Courier);
//         var request = new PickupOrderRequest(
//             new Dictionary<Guid, PickupOrderItemRequest>()
//         );
//         var expectedOrder = new OrderResponse(orderId,
//             userId,
//             OrderStatus.PickedUp,
//             "street",
//             "city",
//             "zipcode",
//             null,
//             null,
//             null,
//             null,
//             DateTime.UtcNow,
//             null,
//             null,
//             null,
//             new List<OrderItemResponse>(),
//             null,
//             null,
//             tariffId);
//         _orderService.Setup(x => x.PickupOrderAsync(orderId, userId, request))
//             .ReturnsAsync(Result<OrderResponse>.Success(expectedOrder));
//         var result = await _controller.PickupAsync(orderId, request);
//         var okResult = Assert.IsType<OkObjectResult>(result.Result);
//
//         Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
//         _orderService.Verify(x => x.PickupOrderAsync(orderId, userId, request), Times.Once);
//     }
//
//     [Fact]
//     public async Task PickupAsync_WhenOrderNotFound_ReturnsNotFound()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var request = new PickupOrderRequest(new Dictionary<Guid, PickupOrderItemRequest>());
//         SetUser(userId, UserRole.Courier);
//         _orderService
//             .Setup(x => x.PickupOrderAsync(orderId, userId, request))
//             .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.NotFound, "Not found"));
//         var result = await _controller.PickupAsync(orderId, request);
//         var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
//         Assert.Equal(StatusCodes.Status404NotFound, notFoundResult.StatusCode);
//         var problem = Assert.IsType<ProblemDetails>(notFoundResult.Value);
//         Assert.Equal("Resource not found", problem.Title);
//         _orderService.Verify(
//             x => x.PickupOrderAsync(orderId, userId, request),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task PickupAsync_WhenForbidden_ReturnsForbidden()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var request = new PickupOrderRequest(new Dictionary<Guid, PickupOrderItemRequest>());
//         SetUser(userId, UserRole.Client);
//         _orderService
//             .Setup(x => x.PickupOrderAsync(orderId, userId, request))
//             .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.Forbidden, "Forbidden"));
//         var result = await _controller.PickupAsync(orderId, request);
//         var forbidResult = Assert.IsType<ObjectResult>(result.Result);
//         Assert.Equal(StatusCodes.Status403Forbidden, forbidResult.StatusCode);
//         var problem = Assert.IsType<ProblemDetails>(forbidResult.Value);
//         Assert.Equal("Forbidden", problem.Title);
//         _orderService.Verify(
//             x => x.PickupOrderAsync(orderId, userId, request),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task PickupAsync_WhenConflict_ReturnsConflict()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var request = new PickupOrderRequest(new Dictionary<Guid, PickupOrderItemRequest>());
//         SetUser(userId, UserRole.Courier);
//         _orderService.Setup(x => x.PickupOrderAsync(orderId, userId, request))
//             .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.Conflict, "Conflict"));
//         var result = await _controller.PickupAsync(orderId, request);
//         var conflictObjectResult = Assert.IsType<ConflictObjectResult>(result.Result);
//         Assert.Equal(StatusCodes.Status409Conflict, conflictObjectResult.StatusCode);
//         var problem = Assert.IsType<ProblemDetails>(conflictObjectResult.Value);
//         Assert.Equal("Conflict", problem.Title);
//         _orderService.Verify(
//             x => x.PickupOrderAsync(orderId, userId, request),
//             Times.Once
//         );
//     }
//
//     [Fact]
//     public async Task PickupAsync_WhenInvalidRequest_ReturnsBadRequest()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.Empty;
//         var request = new PickupOrderRequest(new Dictionary<Guid, PickupOrderItemRequest>());
//         SetUser(userId, UserRole.Courier);
//         _orderService.Setup(x => x.PickupOrderAsync(orderId, userId, request))
//             .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.InvalidRequest, "Invalid Request"));
//         var result = await _controller.PickupAsync(orderId, request);
//         var badRequestObjectResult = Assert.IsType<BadRequestObjectResult>(result.Result);
//         Assert.Equal(StatusCodes.Status400BadRequest, badRequestObjectResult.StatusCode);
//         var problem = Assert.IsType<ProblemDetails>(badRequestObjectResult.Value);
//         Assert.Equal("Bad Request", problem.Title);
//         _orderService.Verify(x => x.PickupOrderAsync(orderId, userId, request), Times.Once);
//     }
//
//     [Fact]
//     public async Task CompleteAsync_WhenSuccessful_ReturnsOk()
//     {
//         var userId = Guid.NewGuid();
//         var tariffId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         var expectedOrder = new OrderResponse(orderId,
//             userId,
//             OrderStatus.Completed,
//             "street",
//             "city",
//             "zipcode",
//             null,
//             null,
//             null,
//             null,
//             DateTime.UtcNow,
//             null,
//             null,
//             null,
//             new List<OrderItemResponse>(),
//             null,
//             null,
//             tariffId);
//         SetUser(userId, UserRole.Courier);
//         _orderService.Setup(x => x.CompleteOrderAsync(orderId, userId))
//             .ReturnsAsync(Result<OrderResponse>.Success(expectedOrder));
//         var result = await _controller.CompleteAsync(orderId);
//         var okResult = Assert.IsType<OkObjectResult>(result.Result);
//         Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
//         _orderService.Verify(
//             x => x.CompleteOrderAsync(orderId, userId),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task CompleteAsync_WhenOrderNotFound_ReturnsNotFound()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         SetUser(userId, UserRole.Courier);
//         _orderService
//             .Setup(x => x.CompleteOrderAsync(orderId, userId))
//             .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.NotFound, "Not found"));
//         var result = await _controller.CompleteAsync(orderId);
//         var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
//         Assert.Equal(StatusCodes.Status404NotFound, notFoundResult.StatusCode);
//         var problem = Assert.IsType<ProblemDetails>(notFoundResult.Value);
//         Assert.Equal("Resource not found", problem.Title);
//         _orderService.Verify(
//             x => x.CompleteOrderAsync(orderId, userId),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task CompleteAsync_WhenForbidden_ReturnsForbidden()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         SetUser(userId, UserRole.Client);
//         _orderService
//             .Setup(x => x.CompleteOrderAsync(orderId, userId))
//             .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.Forbidden, "Forbidden"));
//         var result = await _controller.CompleteAsync(orderId);
//         var forbidResult = Assert.IsType<ObjectResult>(result.Result);
//         Assert.Equal(StatusCodes.Status403Forbidden, forbidResult.StatusCode);
//         var problem = Assert.IsType<ProblemDetails>(forbidResult.Value);
//         Assert.Equal("Forbidden", problem.Title);
//         _orderService.Verify(
//             x => x.CompleteOrderAsync(orderId, userId),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task CompleteAsync_WhenConflict_ReturnsConflict()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         SetUser(userId, UserRole.Courier);
//         _orderService.Setup(x => x.CompleteOrderAsync(orderId, userId))
//             .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.Conflict, "Conflict"));
//         var result = await _controller.CompleteAsync(orderId);
//         var conflictObjectResult = Assert.IsType<ConflictObjectResult>(result.Result);
//         Assert.Equal(StatusCodes.Status409Conflict, conflictObjectResult.StatusCode);
//         var problem = Assert.IsType<ProblemDetails>(conflictObjectResult.Value);
//         Assert.Equal("Conflict", problem.Title);
//         _orderService.Verify(
//             x => x.CompleteOrderAsync(orderId, userId),
//             Times.Once
//         );
//     }
//
//     [Fact]
//     public async Task CompleteAsync_WhenInvalidRequest_ReturnsBadRequest()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.Empty;
//         SetUser(userId, UserRole.Courier);
//         _orderService.Setup(x => x.CompleteOrderAsync(orderId, userId))
//             .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.InvalidRequest, "Invalid Request"));
//         var result = await _controller.CompleteAsync(orderId);
//         var badRequestObjectResult = Assert.IsType<BadRequestObjectResult>(result.Result);
//         Assert.Equal(StatusCodes.Status400BadRequest, badRequestObjectResult.StatusCode);
//         var problem = Assert.IsType<ProblemDetails>(badRequestObjectResult.Value);
//         Assert.Equal("Bad Request", problem.Title);
//         _orderService.Verify(x => x.CompleteOrderAsync(orderId, userId), Times.Once);
//     }
//
//     [Fact]
//     public async Task AvailableOrders_WhenOrdersExist_ReturnsOk()
//     {
//         var tariffId = Guid.NewGuid();
//         var orderId1 = Guid.NewGuid();
//         var orderId2 = Guid.NewGuid();
//         var userId = Guid.NewGuid();
//         List<OrderResponse> orders = new List<OrderResponse>
//         {
//             new OrderResponse(orderId1,
//                 userId,
//                 OrderStatus.Created,
//                 "street",
//                 "city",
//                 "zipcode",
//                 null,
//                 null,
//                 null,
//                 null,
//                 DateTime.UtcNow,
//                 null,
//                 null,
//                 null,
//                 new List<OrderItemResponse>(),
//                 null,
//                 null,
//                 tariffId),
//             new OrderResponse(orderId2, userId,
//                 OrderStatus.Created,
//                 "street",
//                 "city",
//                 "zipcode",
//                 null,
//                 null,
//                 null,
//                 null,
//                 DateTime.UtcNow,
//                 null,
//                 null,
//                 null,
//                 new List<OrderItemResponse>(),
//                 null,
//                 null,
//                 tariffId)
//         };
//         SetUser(userId, UserRole.Courier);
//         _orderService
//             .Setup(x => x.GetAvailableOrdersAsync())
//             .ReturnsAsync(orders);
//         var result = await _controller.GetAvailableOrdersAsync();
//         var okResult = Assert.IsType<OkObjectResult>(result.Result);
//         var orderResponse = Assert.IsType<List<OrderResponse>>(okResult.Value);
//         Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
//         Assert.Equal(orders[0].Id, orderResponse[0].Id);
//         Assert.Equal(orders[1].Id, orderResponse[1].Id);
//         _orderService.Verify(
//             x => x.GetAvailableOrdersAsync(),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task AvailableOrders_WhenNoOrdersExist_ReturnsEmptyList()
//     {
//         var userId = Guid.NewGuid();
//         List<OrderResponse> orders = new List<OrderResponse>();
//         SetUser(userId, UserRole.Courier);
//         _orderService
//             .Setup(x => x.GetAvailableOrdersAsync())
//             .ReturnsAsync(orders);
//         var result = await _controller.GetAvailableOrdersAsync();
//         var okResult = Assert.IsType<OkObjectResult>(result.Result);
//         var orderResponse = Assert.IsType<List<OrderResponse>>(okResult.Value);
//
//         Assert.Empty(orderResponse);
//         Assert.IsType<OkObjectResult>(result.Result);
//         _orderService.Verify(
//             x => x.GetAvailableOrdersAsync(),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task GetAsync_InvalidRequest_ReturnsBadRequest()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.Empty;
//         SetUser(userId, UserRole.Admin);
//         _orderService
//             .Setup(x => x.GetByIdAsync(orderId, userId, UserRole.Admin))
//             .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.InvalidRequest, "Invalid Request"));
//         var result = await _controller.GetAsync(orderId);
//         var badRequestObjectResult = Assert.IsType<BadRequestObjectResult>(result.Result);
//         Assert.Equal(StatusCodes.Status400BadRequest, badRequestObjectResult.StatusCode);
//         var problem = Assert.IsType<ProblemDetails>(badRequestObjectResult.Value);
//         Assert.Equal("Bad Request", problem.Title);
//         _orderService.Verify(
//             x => x.GetByIdAsync(orderId, userId, UserRole.Admin),
//             Times.Once);
//     }
//
//     [Fact]
//     public async Task GetAsync_InvalidRole_ReturnsForbidden()
//     {
//         var userId = Guid.NewGuid();
//         var orderId = Guid.NewGuid();
//         SetUserWithInvalidRole(userId);
//         _orderService
//             .Setup(x => x.GetByIdAsync(orderId, userId, UserRole.Admin))
//             .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.Forbidden, "Forbidden"));
//         var result = await _controller.GetAsync(orderId);
//         var forbiddenResult = Assert.IsType<ObjectResult>(result.Result);
//         Assert.Equal(StatusCodes.Status403Forbidden, forbiddenResult.StatusCode);
//         var problem = Assert.IsType<ProblemDetails>(forbiddenResult.Value);
//         Assert.Equal("Forbidden", problem.Title);
//     }
//
//     [Fact]
//     public async Task TakeOrderAsync_MissingUserId_ReturnsBadRequest()
//     {
//         var orderId = Guid.NewGuid();
//         SetUserWithInvalidId(UserRole.Courier);
//         var result = await _controller.TakeOrderAsync(orderId);
//         var badRequestObjectResult =
//             Assert.IsType<BadRequestObjectResult>(result.Result);
//         Assert.Equal(
//             StatusCodes.Status400BadRequest,
//             badRequestObjectResult.StatusCode);
//         var problem = Assert.IsType<ProblemDetails>(badRequestObjectResult.Value);
//         Assert.Equal("Bad Request", problem.Title);
//         _orderService.Verify(
//             x => x.TakeOrderAsync(It.IsAny<Guid>(), It.IsAny<Guid>()),
//             Times.Never);
//     }
//
//     [Fact]
//     public async Task PickupAsync_MissingUserId_ReturnsBadRequest()
//     {
//         var orderId = Guid.NewGuid();
//         var request = new PickupOrderRequest(new Dictionary<Guid, PickupOrderItemRequest>());
//         SetUserWithInvalidId(UserRole.Courier);
//         var result = await _controller.PickupAsync(orderId, request);
//         var badRequestObjectResult =
//             Assert.IsType<BadRequestObjectResult>(result.Result);
//         Assert.Equal(
//             StatusCodes.Status400BadRequest,
//             badRequestObjectResult.StatusCode);
//         var problem = Assert.IsType<ProblemDetails>(badRequestObjectResult.Value);
//         Assert.Equal("Bad Request", problem.Title);
//         _orderService.Verify(
//             x => x.PickupOrderAsync(
//                 It.IsAny<Guid>(),
//                 It.IsAny<Guid>(),
//                 It.IsAny<PickupOrderRequest>()),
//             Times.Never);
//     }
//
//     [Fact]
//     public async Task CompleteAsync_MissingUserId_ReturnsBadRequest()
//     {
//         var orderId = Guid.NewGuid();
//         SetUserWithInvalidId(UserRole.Courier);
//         var result = await _controller.CompleteAsync(orderId);
//         var badRequestObjectResult =
//             Assert.IsType<BadRequestObjectResult>(result.Result);
//         Assert.Equal(StatusCodes.Status400BadRequest, badRequestObjectResult.StatusCode);
//         var problem = Assert.IsType<ProblemDetails>(badRequestObjectResult.Value);
//         Assert.Equal("Bad Request", problem.Title);
//         _orderService.Verify(
//             x => x.CompleteOrderAsync(It.IsAny<Guid>(), It.IsAny<Guid>()),
//             Times.Never);
//     }
// }
