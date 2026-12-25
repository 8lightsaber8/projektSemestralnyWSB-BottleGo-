using System.Security.Claims;
using KaucjaGoProjektSemestralny.Common.Results;
using KaucjaGoProjektSemestralny.Controllers;
using KaucjaGoProjektSemestralny.Dtos.Orders;
using KaucjaGoProjektSemestralny.Enums;
using KaucjaGoProjektSemestralny.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace KaucjaGoProjektSemestralny.UnitTests.Controllers;

public class OrdersControllerTests
{
    private readonly OrdersController _controller;
    private readonly Mock<IOrderService> _orderService;

    private void SetUser(Guid userId, UserRole userRole)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Role, userRole.ToString()),
        };

        var identity = new ClaimsIdentity(claims);
        var claimsPrincipal = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = claimsPrincipal
            }
        };
    }

    private void SetUserWithInvalidRole(Guid userId)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Role, "InvalidRole")
        };

        var identity = new ClaimsIdentity(claims);
        var claimsPrincipal = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = claimsPrincipal
            }
        };
    }

    private void SetUserWithInvalidId(UserRole userRole)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Role, userRole.ToString())
        };

        var identity = new ClaimsIdentity(claims);
        var claimsPrincipal = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = claimsPrincipal
            }
        };
    }

    private void SetUserWithMalformedId(UserRole userRole)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, "not-a-guid"),
            new(ClaimTypes.Role, userRole.ToString())
        };

        var identity = new ClaimsIdentity(claims);
        var claimsPrincipal = new ClaimsPrincipal(identity);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = claimsPrincipal
            }
        };
    }

    public OrdersControllerTests()
    {
        _orderService = new Mock<IOrderService>();
        _controller = new OrdersController(_orderService.Object);
    }

    [Fact]
    public async Task CreateAsync_WhenRequestIsValid_ReturnsCreatedAtRoute()
    {
        var tariffId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var expectedResponse = new OrderResponse(
            orderId,
            userId,
            OrderStatus.Created,
            "street",
            "city",
            "zipcode",
            null,
            null,
            null,
            null,
            DateTime.UtcNow,
            null,
            null,
            null,
            new List<OrderItemResponse>(),
            null,
            null,
            tariffId
        );
        SetUser(userId, UserRole.Client);
        var request = new CreateOrderRequest(tariffId, "street", "city", "state", "zipcode",
            new List<CreateOrderItemRequest>
            {
                new CreateOrderItemRequest(PackagingType.MetalCan, 2)
            });
        _orderService
            .Setup(x => x.CreateAsync(request, userId))
            .ReturnsAsync(Result<OrderResponse>.Success(expectedResponse));
        var result = await _controller.CreateAsync(request);
        var createdResult = Assert.IsType<CreatedAtRouteResult>(result.Result);
        Assert.Equal("GetOrderById", createdResult.RouteName);
        Assert.NotNull(createdResult.RouteValues);
        Assert.Equal(orderId, createdResult.RouteValues["id"]);
        Assert.Equal(StatusCodes.Status201Created, createdResult.StatusCode);
        var response = Assert.IsType<OrderResponse>(createdResult.Value);

        Assert.Equal(expectedResponse.Id, response.Id);
        Assert.Equal(expectedResponse.ClientId, response.ClientId);
        Assert.Equal(expectedResponse.Status, response.Status);
        _orderService.Verify(
            x => x.CreateAsync(request, userId),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenServiceReturnsInvalidRequest_ReturnsBadRequest()
    {
        var tariffId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        SetUser(userId, UserRole.Client);
        var request = new CreateOrderRequest(tariffId, "street", "city", "state", "zipcode",
            new List<CreateOrderItemRequest>
            {
                new CreateOrderItemRequest(PackagingType.MetalCan, 2)
            });
        _orderService
            .Setup(x => x.CreateAsync(request, userId))
            .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.InvalidRequest, "Bad request", "INVALID_REQUEST"));
        var result = await _controller.CreateAsync(request);
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequestResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(badRequestResult.Value);

        Assert.Equal("Bad Request", problem.Title);
        Assert.Equal("Bad request", problem.Detail);
        _orderService.Verify(
            x => x.CreateAsync(request, userId),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenServiceReturnsConflict_ReturnsConflict()
    {
        var tariffId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        SetUser(userId, UserRole.Client);
        var request = new CreateOrderRequest(tariffId, "street", "city", "state", "zipcode",
            new List<CreateOrderItemRequest>
            {
                new CreateOrderItemRequest(PackagingType.MetalCan, 2)
            });
        _orderService
            .Setup(x => x.CreateAsync(request, userId))
            .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.Conflict, "Conflict", "Conflict"));
        var result = await _controller.CreateAsync(request);
        var conflictObjectResult = Assert.IsType<ConflictObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status409Conflict, conflictObjectResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(conflictObjectResult.Value);

        Assert.Equal("Conflict", problem.Title);
        Assert.Equal("Conflict", problem.Detail);
        _orderService.Verify(
            x => x.CreateAsync(request, userId),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenServiceReturnsForbidden_ReturnsForbidden()
    {
        var tariffId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        SetUser(userId, UserRole.Client);
        var request = new CreateOrderRequest(tariffId, "street", "city", "state", "zipcode",
            new List<CreateOrderItemRequest>
            {
                new CreateOrderItemRequest(PackagingType.MetalCan, 2)
            });
        _orderService
            .Setup(x => x.CreateAsync(request, userId))
            .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.Forbidden, "Forbidden", "Forbidden"));
        var result = await _controller.CreateAsync(request);
        var forbidResult = Assert.IsType<ObjectResult>(result.Result);

        Assert.Equal(StatusCodes.Status403Forbidden, forbidResult.StatusCode);

        var problem = Assert.IsType<ApiProblemDetails>(forbidResult.Value);

        Assert.Equal("Forbidden", problem.Title);
        _orderService.Verify(
            x => x.CreateAsync(request, userId),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenServiceReturnsNotFound_ReturnsNotFound()
    {
        var tariffId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        SetUser(userId, UserRole.Client);
        var request = new CreateOrderRequest(tariffId, "street", "city", "state", "zipcode",
            new List<CreateOrderItemRequest>
            {
                new CreateOrderItemRequest(PackagingType.MetalCan, 2)
            });
        _orderService
            .Setup(x => x.CreateAsync(request, userId))
            .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.NotFound, "Not Found", "NOT_FOUND"));
        var result = await _controller.CreateAsync(request);
        var notFoundObjectResult = Assert.IsType<NotFoundObjectResult>(result.Result);

        Assert.Equal(StatusCodes.Status404NotFound, notFoundObjectResult.StatusCode);

        var problem = Assert.IsType<ApiProblemDetails>(notFoundObjectResult.Value);

        Assert.Equal("Resource not found", problem.Title);
        _orderService.Verify(
            x => x.CreateAsync(request, userId),
            Times.Once);
    }

    [Fact]
    public async Task GetAsync_WhenOrderExists_ReturnsOk()
    {
        var tariffId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var expectedResponse = new OrderResponse(
            orderId,
            userId,
            OrderStatus.Created,
            "street",
            "city",
            "zipcode",
            null,
            null,
            null,
            null,
            DateTime.UtcNow,
            null,
            null,
            null,
            new List<OrderItemResponse>(),
            null,
            null,
            tariffId
        );
        SetUser(userId, UserRole.Admin);
        _orderService
            .Setup(x => x.GetByIdAsync(orderId, userId, UserRole.Admin))
            .ReturnsAsync(Result<OrderResponse>.Success(expectedResponse));
        var result = await _controller.GetAsync(orderId);
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
        var response = Assert.IsType<OrderResponse>(okResult.Value);

        Assert.Equal(expectedResponse.Id, response.Id);
        Assert.Equal(expectedResponse.ClientId, response.ClientId);
        Assert.Equal(expectedResponse.Status, response.Status);
        _orderService.Verify(
            x => x.GetByIdAsync(orderId, userId, UserRole.Admin),
            Times.Once);
    }

    [Fact]
    public async Task GetAsync_WhenOrderDoesNotExist_ReturnsNotFound()
    {
        var orderId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        SetUser(userId, UserRole.Admin);
        _orderService
            .Setup(x => x.GetByIdAsync(orderId, userId, UserRole.Admin))
            .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.NotFound, "Not Found", "NOT_FOUND"));
        var result = await _controller.GetAsync(orderId);
        var notFoundObjectResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status404NotFound, notFoundObjectResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(notFoundObjectResult.Value);
        Assert.Equal("Resource not found", problem.Title);
        _orderService.Verify(
            x => x.GetByIdAsync(orderId, userId, UserRole.Admin),
            Times.Once);
    }

    [Fact]
    public async Task GetAsync_WhenUserIsNotAuthorized_ReturnsForbidden()
    {
        var orderId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        SetUser(userId, UserRole.Client);
        _orderService
            .Setup(x => x.GetByIdAsync(orderId, userId, UserRole.Client))
            .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.Forbidden, "Forbidden", "FORBIDDEN"));
        var result = await _controller.GetAsync(orderId);
        var forbidResult = Assert.IsType<ObjectResult>(result.Result);

        Assert.Equal(StatusCodes.Status403Forbidden, forbidResult.StatusCode);

        var problem = Assert.IsType<ApiProblemDetails>(forbidResult.Value);

        Assert.Equal("Forbidden", problem.Title);
        _orderService.Verify(
            x => x.GetByIdAsync(orderId, userId, UserRole.Client),
            Times.Once);
    }

    [Fact]
    public async Task GetAllOrdersAsync_WhenOrdersExist_ReturnsOk()
    {
        var tariffId = Guid.NewGuid();
        var orderId1 = Guid.NewGuid();
        var orderId2 = Guid.NewGuid();
        var userId = Guid.NewGuid();
        List<OrderResponse> orders = new List<OrderResponse>
        {
            new OrderResponse(orderId1,
                userId,
                OrderStatus.Created,
                "street",
                "city",
                "zipcode",
                null,
                null,
                null,
                null,
                DateTime.UtcNow,
                null,
                null,
                null,
                new List<OrderItemResponse>(),
                null,
                null,
                tariffId),
            new OrderResponse(orderId2, userId,
                OrderStatus.Created,
                "street",
                "city",
                "zipcode",
                null,
                null,
                null,
                null,
                DateTime.UtcNow,
                null,
                null,
                null,
                new List<OrderItemResponse>(),
                null,
                null,
                tariffId)
        };
        SetUser(userId, UserRole.Admin);
        _orderService
            .Setup(x => x.GetAllOrdersAsync(userId, UserRole.Admin))
            .ReturnsAsync(orders);
        var result = await _controller.GetAllOrdersAsync();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
        var orderResponse = Assert.IsType<List<OrderResponse>>(okResult.Value);
        Assert.Equal(orders[0].Id, orderResponse[0].Id);
        Assert.Equal(orders[1].Id, orderResponse[1].Id);
        _orderService.Verify(
            x => x.GetAllOrdersAsync(userId, UserRole.Admin),
            Times.Once);
    }

    [Fact]
    public async Task GetAllOrdersAsync_WhenNoOrdersExist_ReturnsEmptyList()
    {
        var userId = Guid.NewGuid();
        List<OrderResponse> orders = new List<OrderResponse>();
        SetUser(userId, UserRole.Admin);
        _orderService
            .Setup(x => x.GetAllOrdersAsync(userId, UserRole.Admin))
            .ReturnsAsync(orders);
        var result = await _controller.GetAllOrdersAsync();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var orderResponse = Assert.IsType<List<OrderResponse>>(okResult.Value);
        Assert.Empty(orderResponse);
        _orderService.Verify(
            x => x.GetAllOrdersAsync(userId, UserRole.Admin),
            Times.Once);
    }

    [Fact]
    public async Task GetAllOrdersAsync_WhenRoleClaimIsInvalid_ReturnsForbidden()
    {
        var userId = Guid.NewGuid();
        SetUserWithInvalidRole(userId);
        var result = await _controller.GetAllOrdersAsync();
        var forbidResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status403Forbidden, forbidResult.StatusCode);
        _orderService.Verify(
            x => x.GetAllOrdersAsync(
                It.IsAny<Guid>(),
                It.IsAny<UserRole>()),
            Times.Never);
    }

    [Fact]
    public async Task GetAllOrdersAsync_WhenUserIdClaimIsMissing_ReturnsUnauthorized()
    {
        SetUserWithInvalidId(UserRole.Admin);
        var result = await _controller.GetAllOrdersAsync();
        var unauthorizedResult = Assert.IsType<UnauthorizedResult>(result.Result);

        Assert.Equal(
            StatusCodes.Status401Unauthorized,
            unauthorizedResult.StatusCode);
        _orderService.Verify(
            x => x.GetAllOrdersAsync(
                It.IsAny<Guid>(),
                It.IsAny<UserRole>()),
            Times.Never);
    }

    [Fact]
    public async Task TakeOrderAsync_WhenSuccessful_ReturnsOk()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        var tariffId = Guid.NewGuid();
        var expectedOrder = new OrderResponse(orderId,
            userId,
            OrderStatus.Assigned,
            "street",
            "city",
            "zipcode",
            null,
            null,
            null,
            null,
            DateTime.UtcNow,
            null,
            null,
            null,
            new List<OrderItemResponse>(),
            null,
            null,
            tariffId);
        SetUser(userId, UserRole.Courier);
        _orderService
            .Setup(x => x.TakeOrderAsync(orderId, userId))
            .ReturnsAsync(Result<OrderResponse>.Success(expectedOrder));
        var result = await _controller.TakeOrderAsync(orderId);
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var orderResponse = Assert.IsType<OrderResponse>(okResult.Value);
        Assert.Equal(OrderStatus.Assigned, orderResponse.Status);
        _orderService.Verify(
            x => x.TakeOrderAsync(orderId, userId),
            Times.Once);
    }

    [Fact]
    public async Task TakeOrderAsync_WhenOrderNotFound_ReturnsNotFound()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        SetUser(userId, UserRole.Courier);
        _orderService
            .Setup(x => x.TakeOrderAsync(orderId, userId))
            .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.NotFound, "Not found", "FORBIDD"));
        var result = await _controller.TakeOrderAsync(orderId);
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status404NotFound, notFoundResult.StatusCode);
        _orderService.Verify(
            x => x.TakeOrderAsync(orderId, userId),
            Times.Once);
    }

    [Fact]
    public async Task TakeOrderAsync_WhenForbidden_ReturnsForbidden()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        SetUser(userId, UserRole.Client);
        _orderService
            .Setup(x => x.TakeOrderAsync(orderId, userId))
            .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.Forbidden, "Forbidden", "FORBIDD"));
        var result = await _controller.TakeOrderAsync(orderId);
        var forbidResult = Assert.IsType<ObjectResult>(result.Result);

        Assert.Equal(StatusCodes.Status403Forbidden, forbidResult.StatusCode);

        var problem = Assert.IsType<ApiProblemDetails>(forbidResult.Value);

        Assert.Equal("Forbidden", problem.Title);
        _orderService.Verify(
            x => x.TakeOrderAsync(orderId, userId),
            Times.Once);
    }

    [Fact]
    public async Task TakeOrderAsync_WhenConflict_ReturnsConflict()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        SetUser(userId, UserRole.Courier);
        _orderService
            .Setup(x => x.TakeOrderAsync(orderId, userId))
            .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.Conflict, "Conflict", "CONFLICT"));
        var result = await _controller.TakeOrderAsync(orderId);
        var conflictResult = Assert.IsType<ConflictObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status409Conflict, conflictResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(conflictResult.Value);
        Assert.Equal("Conflict", problem.Title);
        _orderService.Verify(
            x => x.TakeOrderAsync(orderId, userId),
            Times.Once);
    }

    [Fact]
    public async Task TakeOrderAsync_WhenInvalidRequest_ReturnsBadRequest()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        SetUser(userId, UserRole.Courier);
        _orderService
            .Setup(x => x.TakeOrderAsync(orderId, userId))
            .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.InvalidRequest, "Bad Request", "Invalid Request"));
        var result = await _controller.TakeOrderAsync(orderId);
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequestResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(badRequestResult.Value);
        Assert.Equal("Bad Request", problem.Title);
        _orderService.Verify(
            x => x.TakeOrderAsync(orderId, userId),
            Times.Once);
    }

    [Fact]
    public async Task PickupOrder_WhenSuccessful_ReturnsOk()
    {
        var userId = Guid.NewGuid();
        var tariffId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        SetUser(userId, UserRole.Courier);
        var expectedOrder = new OrderResponse(orderId,
            userId,
            OrderStatus.PickedUp,
            "street",
            "city",
            "zipcode",
            null,
            null,
            null,
            null,
            DateTime.UtcNow,
            null,
            null,
            null,
            new List<OrderItemResponse>(),
            null,
            null,
            tariffId);
        _orderService.Setup(x => x.PickupOrderAsync(orderId, userId))
            .ReturnsAsync(Result<OrderResponse>.Success(expectedOrder));
        var result = await _controller.PickupOrder(orderId);
        var okResult = Assert.IsType<OkObjectResult>(result.Result);

        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
        _orderService.Verify(x => x.PickupOrderAsync(orderId, userId), Times.Once);
    }

    [Fact]
    public async Task PickupOrder_WhenOrderNotFound_ReturnsNotFound()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        SetUser(userId, UserRole.Courier);
        _orderService
            .Setup(x => x.PickupOrderAsync(orderId, userId))
            .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.NotFound, "Not found", "ORDER_NOT_FOUND"));
        var result = await _controller.PickupOrder(orderId);
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status404NotFound, notFoundResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(notFoundResult.Value);
        Assert.Equal("Resource not found", problem.Title);
        _orderService.Verify(
            x => x.PickupOrderAsync(orderId, userId),
            Times.Once);
    }

    [Fact]
    public async Task PickupOrder_WhenForbidden_ReturnsForbidden()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        SetUser(userId, UserRole.Client);
        _orderService
            .Setup(x => x.PickupOrderAsync(orderId, userId))
            .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.Forbidden, "Forbidden", "ORDER_ACCESS_FORBIDDEN"));
        var result = await _controller.PickupOrder(orderId);
        var forbidResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status403Forbidden, forbidResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(forbidResult.Value);
        Assert.Equal("Forbidden", problem.Title);
        _orderService.Verify(
            x => x.PickupOrderAsync(orderId, userId),
            Times.Once);
    }

    [Fact]
    public async Task PickupOrder_WhenConflict_ReturnsConflict()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        SetUser(userId, UserRole.Courier);
        _orderService.Setup(x => x.PickupOrderAsync(orderId, userId))
            .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.Conflict, "Conflict",
                "ORDER_NOT_AVAILABLE_FOR_PICKUP"));
        var result = await _controller.PickupOrder(orderId);
        var conflictObjectResult = Assert.IsType<ConflictObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status409Conflict, conflictObjectResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(conflictObjectResult.Value);
        Assert.Equal("Conflict", problem.Title);
        _orderService.Verify(
            x => x.PickupOrderAsync(orderId, userId),
            Times.Once
        );
    }

    [Fact]
    public async Task PickupOrder_WhenInvalidRequest_ReturnsBadRequest()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.Empty;
        SetUser(userId, UserRole.Courier);
        _orderService.Setup(x => x.PickupOrderAsync(orderId, userId))
            .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.InvalidRequest, "Invalid Request",
                "INVALID_REQUEST"));
        var result = await _controller.PickupOrder(orderId);
        var badRequestObjectResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequestObjectResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(badRequestObjectResult.Value);
        Assert.Equal("Bad Request", problem.Title);
        _orderService.Verify(x => x.PickupOrderAsync(orderId, userId), Times.Once);
    }

    [Fact]
    public async Task CompleteOrder_WhenSuccessful_ReturnsOk()
    {
        var userId = Guid.NewGuid();
        var tariffId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        var expectedOrder = new OrderResponse(orderId,
            userId,
            OrderStatus.Completed,
            "street",
            "city",
            "zipcode",
            null,
            null,
            null,
            null,
            DateTime.UtcNow,
            null,
            null,
            null,
            new List<OrderItemResponse>(),
            null,
            null,
            tariffId);
        var request = new CompleteOrderRequest(new Dictionary<Guid, CompleteOrderItemRequest>());
        SetUser(userId, UserRole.Courier);
        _orderService.Setup(x => x.CompleteOrderAsync(orderId, userId, request))
            .ReturnsAsync(Result<OrderResponse>.Success(expectedOrder));
        var result = await _controller.CompleteOrder(orderId, request);
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
        _orderService.Verify(
            x => x.CompleteOrderAsync(orderId, userId, request),
            Times.Once);
    }

    [Fact]
    public async Task CompleteOrder_WhenOrderNotFound_ReturnsNotFound()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        var request = new CompleteOrderRequest(new Dictionary<Guid, CompleteOrderItemRequest>());
        SetUser(userId, UserRole.Courier);
        _orderService
            .Setup(x => x.CompleteOrderAsync(orderId, userId, request))
            .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.NotFound, "Not found", "NOT_FOUND"));
        var result = await _controller.CompleteOrder(orderId, request);
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status404NotFound, notFoundResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(notFoundResult.Value);
        Assert.Equal("Resource not found", problem.Title);
        _orderService.Verify(
            x => x.CompleteOrderAsync(orderId, userId, request),
            Times.Once);
    }

    [Fact]
    public async Task CompleteOrder_WhenForbidden_ReturnsForbidden()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        SetUser(userId, UserRole.Client);
        var request = new CompleteOrderRequest(new Dictionary<Guid, CompleteOrderItemRequest>());
        _orderService
            .Setup(x => x.CompleteOrderAsync(orderId, userId, request))
            .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.Forbidden, "Forbidden", "FORBIDDEN"));
        var result = await _controller.CompleteOrder(orderId, request);
        var forbidResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status403Forbidden, forbidResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(forbidResult.Value);
        Assert.Equal("Forbidden", problem.Title);
        _orderService.Verify(
            x => x.CompleteOrderAsync(orderId, userId, request),
            Times.Once);
    }

    [Fact]
    public async Task CompleteOrder_WhenConflict_ReturnsConflict()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        var request = new CompleteOrderRequest(new Dictionary<Guid, CompleteOrderItemRequest>());
        SetUser(userId, UserRole.Courier);
        _orderService.Setup(x => x.CompleteOrderAsync(orderId, userId, request))
            .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.Conflict, "Conflict", "CONFLICT"));
        var result = await _controller.CompleteOrder(orderId, request);
        var conflictObjectResult = Assert.IsType<ConflictObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status409Conflict, conflictObjectResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(conflictObjectResult.Value);
        Assert.Equal("Conflict", problem.Title);
        _orderService.Verify(
            x => x.CompleteOrderAsync(orderId, userId, request),
            Times.Once
        );
    }

    [Fact]
    public async Task CompleteOrder_WhenInvalidRequest_ReturnsBadRequest()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.Empty;
        var request = new CompleteOrderRequest(new Dictionary<Guid, CompleteOrderItemRequest>());
        SetUser(userId, UserRole.Courier);
        _orderService.Setup(x => x.CompleteOrderAsync(orderId, userId, request))
            .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.InvalidRequest, "Invalid Request",
                "INVALID_REQUEST"));
        var result = await _controller.CompleteOrder(orderId, request);
        var badRequestObjectResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequestObjectResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(badRequestObjectResult.Value);
        Assert.Equal("Bad Request", problem.Title);
        _orderService.Verify(x => x.CompleteOrderAsync(orderId, userId, request), Times.Once);
    }

    [Fact]
    public async Task GetAvailableOrdersAsync_WhenOrdersExist_ReturnsOk()
    {
        var tariffId = Guid.NewGuid();
        var orderId1 = Guid.NewGuid();
        var orderId2 = Guid.NewGuid();
        var userId = Guid.NewGuid();

        List<OrderResponse> orders = new List<OrderResponse>
        {
            new OrderResponse(orderId1,
                userId,
                OrderStatus.Created,
                "street",
                "city",
                "zipcode",
                null,
                null,
                null,
                null,
                DateTime.UtcNow,
                null,
                null,
                null,
                new List<OrderItemResponse>(),
                null,
                null,
                tariffId),
            new OrderResponse(orderId2, userId,
                OrderStatus.Created,
                "street",
                "city",
                "zipcode",
                null,
                null,
                null,
                null,
                DateTime.UtcNow,
                null,
                null,
                null,
                new List<OrderItemResponse>(),
                null,
                null,
                tariffId)
        };
        SetUser(userId, UserRole.Courier);
        _orderService
            .Setup(x => x.GetAvailableOrdersAsync())
            .ReturnsAsync(orders);
        var result = await _controller.GetAvailableOrdersAsync();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var orderResponse = Assert.IsType<List<OrderResponse>>(okResult.Value);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
        Assert.Equal(orders[0].Id, orderResponse[0].Id);
        Assert.Equal(orders[1].Id, orderResponse[1].Id);
        _orderService.Verify(
            x => x.GetAvailableOrdersAsync(),
            Times.Once);
    }

    [Fact]
    public async Task GetAvailableOrdersAsync_WhenNoOrdersExist_ReturnsEmptyList()
    {
        var userId = Guid.NewGuid();
        List<OrderResponse> orders = new List<OrderResponse>();
        SetUser(userId, UserRole.Courier);
        _orderService
            .Setup(x => x.GetAvailableOrdersAsync())
            .ReturnsAsync(orders);
        var result = await _controller.GetAvailableOrdersAsync();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var orderResponse = Assert.IsType<List<OrderResponse>>(okResult.Value);

        Assert.Empty(orderResponse);
        _orderService.Verify(
            x => x.GetAvailableOrdersAsync(),
            Times.Once);
    }

    [Fact]
    public async Task GetAsync_InvalidRequest_ReturnsBadRequest()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.Empty;
        SetUser(userId, UserRole.Admin);
        _orderService
            .Setup(x => x.GetByIdAsync(orderId, userId, UserRole.Admin))
            .ReturnsAsync(Result<OrderResponse>.Failure(ResultStatus.InvalidRequest, "Invalid Request",
                "INVALID_REQUEST"));
        var result = await _controller.GetAsync(orderId);
        var badRequestObjectResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequestObjectResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(badRequestObjectResult.Value);
        Assert.Equal("Bad Request", problem.Title);
        _orderService.Verify(
            x => x.GetByIdAsync(orderId, userId, UserRole.Admin),
            Times.Once);
    }

    [Fact]
    public async Task GetAsync_InvalidRole_ReturnsForbidden()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        SetUserWithInvalidRole(userId);
        var result = await _controller.GetAsync(orderId);
        var forbiddenResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status403Forbidden, forbiddenResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(forbiddenResult.Value);
        Assert.Equal("Forbidden", problem.Title);
        _orderService.Verify(
            x => x.GetByIdAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<UserRole>()),
            Times.Never);
    }

    [Fact]
    public async Task TakeOrderAsync_MissingUserId_ReturnsUnauthorized()
    {
        var orderId = Guid.NewGuid();
        SetUserWithInvalidId(UserRole.Courier);
        var result = await _controller.TakeOrderAsync(orderId);
        var unauthorizedResult = Assert.IsType<UnauthorizedResult>(result.Result);

        Assert.Equal(
            StatusCodes.Status401Unauthorized,
            unauthorizedResult.StatusCode);
        _orderService.Verify(
            x => x.TakeOrderAsync(It.IsAny<Guid>(), It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task PickupOrder_MissingUserId_ReturnsUnauthorized()
    {
        var orderId = Guid.NewGuid();
        SetUserWithInvalidId(UserRole.Courier);
        var result = await _controller.PickupOrder(orderId);
        var unauthorizedResult = Assert.IsType<UnauthorizedResult>(result.Result);

        Assert.Equal(
            StatusCodes.Status401Unauthorized,
            unauthorizedResult.StatusCode);
        _orderService.Verify(
            x => x.PickupOrderAsync(It.IsAny<Guid>(), It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task CompleteOrder_MissingUserId_ReturnsUnauthorized()
    {
        var orderId = Guid.NewGuid();
        var request = new CompleteOrderRequest(new Dictionary<Guid, CompleteOrderItemRequest>());
        SetUserWithInvalidId(UserRole.Courier);
        var result = await _controller.CompleteOrder(orderId, request);
        var unauthorizedResult = Assert.IsType<UnauthorizedResult>(result.Result);

        Assert.Equal(
            StatusCodes.Status401Unauthorized,
            unauthorizedResult.StatusCode);
        _orderService.Verify(
            x => x.CompleteOrderAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<CompleteOrderRequest>()),
            Times.Never());
    }

    [Fact]
    public async Task CancelOrderAsync_WhenSuccessful_ReturnsOk()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        var tariffId = Guid.NewGuid();

        var expectedOrder = new OrderResponse(
            orderId,
            userId,
            OrderStatus.Created,
            "street",
            "city",
            "zipcode",
            null,
            null,
            null,
            null,
            DateTime.UtcNow,
            null,
            null,
            null,
            new List<OrderItemResponse>(),
            null,
            null,
            tariffId
        );

        SetUser(userId, UserRole.Client);

        _orderService
            .Setup(x => x.CancelOrderAsync(orderId, userId, UserRole.Client))
            .ReturnsAsync(Result<OrderResponse>.Success(expectedOrder));

        var result = await _controller.CancelOrderAsync(orderId);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);

        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);

        var response = Assert.IsType<OrderResponse>(okResult.Value);

        Assert.Equal(orderId, response.Id);
        Assert.Equal(userId, response.ClientId);
        Assert.Equal(OrderStatus.Created, response.Status);

        _orderService.Verify(
            x => x.CancelOrderAsync(orderId, userId, UserRole.Client),
            Times.Once);
    }

    [Fact]
    public async Task CancelOrderAsync_WhenOrderNotFound_ReturnsNotFound()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.NewGuid();

        SetUser(userId, UserRole.Client);

        _orderService
            .Setup(x => x.CancelOrderAsync(orderId, userId, UserRole.Client))
            .ReturnsAsync(Result<OrderResponse>.Failure(
                ResultStatus.NotFound,
                "Order not found",
                "ORDER_NOT_FOUND"));

        var result = await _controller.CancelOrderAsync(orderId);

        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);

        Assert.Equal(StatusCodes.Status404NotFound, notFoundResult.StatusCode);

        var problem = Assert.IsType<ApiProblemDetails>(notFoundResult.Value);

        Assert.Equal("Resource not found", problem.Title);

        _orderService.Verify(
            x => x.CancelOrderAsync(orderId, userId, UserRole.Client),
            Times.Once);
    }

    [Fact]
    public async Task CancelOrderAsync_WhenForbidden_ReturnsForbidden()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.NewGuid();

        SetUser(userId, UserRole.Client);

        _orderService
            .Setup(x => x.CancelOrderAsync(orderId, userId, UserRole.Client))
            .ReturnsAsync(Result<OrderResponse>.Failure(
                ResultStatus.Forbidden,
                "Forbidden",
                "ORDER_ACCESS_FORBIDDEN"));

        var result = await _controller.CancelOrderAsync(orderId);

        var forbiddenResult = Assert.IsType<ObjectResult>(result.Result);

        Assert.Equal(StatusCodes.Status403Forbidden, forbiddenResult.StatusCode);

        var problem = Assert.IsType<ApiProblemDetails>(forbiddenResult.Value);

        Assert.Equal("Forbidden", problem.Title);

        _orderService.Verify(
            x => x.CancelOrderAsync(orderId, userId, UserRole.Client),
            Times.Once);
    }

    [Fact]
    public async Task CancelOrderAsync_WhenConflict_ReturnsConflict()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.NewGuid();

        SetUser(userId, UserRole.Client);

        _orderService
            .Setup(x => x.CancelOrderAsync(orderId, userId, UserRole.Client))
            .ReturnsAsync(Result<OrderResponse>.Failure(
                ResultStatus.Conflict,
                "Order cannot be cancelled",
                "ORDER_CANNOT_BE_CANCELLED"));

        var result = await _controller.CancelOrderAsync(orderId);

        var conflictResult = Assert.IsType<ConflictObjectResult>(result.Result);

        Assert.Equal(StatusCodes.Status409Conflict, conflictResult.StatusCode);

        var problem = Assert.IsType<ApiProblemDetails>(conflictResult.Value);

        Assert.Equal("Conflict", problem.Title);

        _orderService.Verify(
            x => x.CancelOrderAsync(orderId, userId, UserRole.Client),
            Times.Once);
    }

    [Fact]
    public async Task CancelOrderAsync_WhenInvalidRequest_ReturnsBadRequest()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.Empty;

        SetUser(userId, UserRole.Client);

        _orderService
            .Setup(x => x.CancelOrderAsync(orderId, userId, UserRole.Client))
            .ReturnsAsync(Result<OrderResponse>.Failure(
                ResultStatus.InvalidRequest,
                "Invalid request",
                "INVALID_REQUEST"));

        var result = await _controller.CancelOrderAsync(orderId);

        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);

        Assert.Equal(StatusCodes.Status400BadRequest, badRequestResult.StatusCode);

        var problem = Assert.IsType<ApiProblemDetails>(badRequestResult.Value);

        Assert.Equal("Bad Request", problem.Title);

        _orderService.Verify(
            x => x.CancelOrderAsync(orderId, userId, UserRole.Client),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenUserIdClaimIsMissing_ReturnsUnauthorized()
    {
        var tariffId = Guid.NewGuid();
        var request = new CreateOrderRequest(
            tariffId,
            "street",
            "city",
            "state",
            "zipcode",
            new List<CreateOrderItemRequest>
            {
                new(PackagingType.MetalCan, 2)
            });

        SetUserWithInvalidId(UserRole.Client);

        var result = await _controller.CreateAsync(request);

        var unauthorizedResult = Assert.IsType<UnauthorizedResult>(result.Result);

        Assert.Equal(StatusCodes.Status401Unauthorized, unauthorizedResult.StatusCode);

        _orderService.Verify(
            x => x.CreateAsync(It.IsAny<CreateOrderRequest>(), It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenUserIdClaimIsMalformed_ReturnsUnauthorized()
    {
        var tariffId = Guid.NewGuid();
        var request = new CreateOrderRequest(
            tariffId,
            "street",
            "city",
            "state",
            "zipcode",
            new List<CreateOrderItemRequest>
            {
                new(PackagingType.MetalCan, 2)
            });

        SetUserWithMalformedId(UserRole.Client);

        var result = await _controller.CreateAsync(request);

        var unauthorizedResult = Assert.IsType<UnauthorizedResult>(result.Result);

        Assert.Equal(StatusCodes.Status401Unauthorized, unauthorizedResult.StatusCode);

        _orderService.Verify(
            x => x.CreateAsync(It.IsAny<CreateOrderRequest>(), It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task GetAsync_WhenUserIdClaimIsMissing_ReturnsUnauthorized()
    {
        var orderId = Guid.NewGuid();

        SetUserWithInvalidId(UserRole.Admin);

        var result = await _controller.GetAsync(orderId);

        var unauthorizedResult = Assert.IsType<UnauthorizedResult>(result.Result);

        Assert.Equal(StatusCodes.Status401Unauthorized, unauthorizedResult.StatusCode);

        _orderService.Verify(
            x => x.GetByIdAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<UserRole>()),
            Times.Never);
    }

    [Fact]
    public async Task GetAsync_WhenUserIdClaimIsMalformed_ReturnsUnauthorized()
    {
        var orderId = Guid.NewGuid();

        SetUserWithMalformedId(UserRole.Admin);

        var result = await _controller.GetAsync(orderId);

        var unauthorizedResult = Assert.IsType<UnauthorizedResult>(result.Result);

        Assert.Equal(StatusCodes.Status401Unauthorized, unauthorizedResult.StatusCode);

        _orderService.Verify(
            x => x.GetByIdAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<UserRole>()),
            Times.Never);
    }

    [Fact]
    public async Task GetAllOrdersAsync_WhenUserIdClaimIsMalformed_ReturnsUnauthorized()
    {
        SetUserWithMalformedId(UserRole.Client);

        var result = await _controller.GetAllOrdersAsync();

        var unauthorizedResult = Assert.IsType<UnauthorizedResult>(result.Result);
        Assert.Equal(StatusCodes.Status401Unauthorized, unauthorizedResult.StatusCode);

        _orderService.Verify(
            x => x.GetAllOrdersAsync(
                It.IsAny<Guid>(),
                It.IsAny<UserRole>()),
            Times.Never);
    }

    [Fact]
    public async Task TakeOrderAsync_WhenUserIdClaimIsMalformed_ReturnsUnauthorized()
    {
        var orderId = Guid.NewGuid();

        SetUserWithMalformedId(UserRole.Courier);

        var result = await _controller.TakeOrderAsync(orderId);

        var unauthorizedResult = Assert.IsType<UnauthorizedResult>(result.Result);

        Assert.Equal(StatusCodes.Status401Unauthorized, unauthorizedResult.StatusCode);

        _orderService.Verify(
            x => x.TakeOrderAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task PickupOrder_WhenUserIdClaimIsMalformed_ReturnsUnauthorized()
    {
        var orderId = Guid.NewGuid();

        SetUserWithMalformedId(UserRole.Courier);

        var result = await _controller.PickupOrder(orderId);

        var unauthorizedResult = Assert.IsType<UnauthorizedResult>(result.Result);

        Assert.Equal(StatusCodes.Status401Unauthorized, unauthorizedResult.StatusCode);

        _orderService.Verify(
            x => x.PickupOrderAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task CompleteOrder_WhenUserIdClaimIsMalformed_ReturnsUnauthorized()
    {
        var orderId = Guid.NewGuid();

        SetUserWithMalformedId(UserRole.Courier);

        var result = await _controller.CompleteOrder(orderId, null!);

        var unauthorizedResult = Assert.IsType<UnauthorizedResult>(result.Result);

        Assert.Equal(StatusCodes.Status401Unauthorized, unauthorizedResult.StatusCode);

        _orderService.Verify(
            x => x.CompleteOrderAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<CompleteOrderRequest>()),
            Times.Never);
    }

    [Fact]
    public async Task CancelOrderAsync_WhenUserIdClaimIsMissing_ReturnsUnauthorized()
    {
        var orderId = Guid.NewGuid();

        SetUserWithInvalidId(UserRole.Client);

        var result = await _controller.CancelOrderAsync(orderId);

        var unauthorizedResult = Assert.IsType<UnauthorizedResult>(result.Result);

        Assert.Equal(StatusCodes.Status401Unauthorized, unauthorizedResult.StatusCode);

        _orderService.Verify(
            x => x.CancelOrderAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<UserRole>()),
            Times.Never);
    }

    [Fact]
    public async Task CancelOrderAsync_WhenUserIdClaimIsMalformed_ReturnsUnauthorized()
    {
        var orderId = Guid.NewGuid();

        SetUserWithMalformedId(UserRole.Client);

        var result = await _controller.CancelOrderAsync(orderId);

        var unauthorizedResult = Assert.IsType<UnauthorizedResult>(result.Result);

        Assert.Equal(StatusCodes.Status401Unauthorized, unauthorizedResult.StatusCode);

        _orderService.Verify(
            x => x.CancelOrderAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<UserRole>()),
            Times.Never);
    }

    [Fact]
    public async Task CancelOrderAsync_WhenRoleClaimIsInvalid_ReturnsForbidden()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.NewGuid();

        SetUserWithInvalidRole(userId);

        var result = await _controller.CancelOrderAsync(orderId);

        var forbiddenResult = Assert.IsType<ObjectResult>(result.Result);

        Assert.Equal(StatusCodes.Status403Forbidden, forbiddenResult.StatusCode);

        var problem = Assert.IsType<ApiProblemDetails>(forbiddenResult.Value);

        Assert.Equal("Forbidden", problem.Title);

        _orderService.Verify(
            x => x.CancelOrderAsync(
                It.IsAny<Guid>(),
                It.IsAny<Guid>(),
                It.IsAny<UserRole>()),
            Times.Never);
    }

    [Fact]
    public async Task CancelOrderAsync_WhenSuccessfulAsAdmin_ReturnsOk()
    {
        var userId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        var tariffId = Guid.NewGuid();

        var expectedOrder = new OrderResponse(
            orderId,
            userId,
            OrderStatus.Created,
            "street",
            "city",
            "zipcode",
            null,
            null,
            null,
            null,
            DateTime.UtcNow,
            null,
            null,
            null,
            new List<OrderItemResponse>(),
            null,
            null,
            tariffId
        );

        SetUser(userId, UserRole.Admin);

        _orderService
            .Setup(x => x.CancelOrderAsync(orderId, userId, UserRole.Admin))
            .ReturnsAsync(Result<OrderResponse>.Success(expectedOrder));

        var result = await _controller.CancelOrderAsync(orderId);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);

        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);

        var response = Assert.IsType<OrderResponse>(okResult.Value);

        Assert.Equal(orderId, response.Id);
        Assert.Equal(userId, response.ClientId);
        Assert.Equal(OrderStatus.Created, response.Status);

        _orderService.Verify(
            x => x.CancelOrderAsync(orderId, userId, UserRole.Admin),
            Times.Once);
    }
}
