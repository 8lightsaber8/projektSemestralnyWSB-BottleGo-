using KaucjaGoProjektSemestralny.Dtos.Orders;
using KaucjaGoProjektSemestralny.Interfaces;
using KaucjaGoProjektSemestralny.Enums;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace KaucjaGoProjektSemestralny.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ApiControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService) =>
        _orderService = orderService;

    [Authorize(Roles = nameof(UserRole.Client))]
    [HttpPost]
    public async Task<ActionResult<OrderResponse>> CreateAsync(
        [FromBody] CreateOrderRequest request)
    {
        var clientId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await _orderService.CreateAsync(request, clientId);

        if (!result.IsSuccess)
            return HandleResult(result);

        return CreatedAtRoute(
            "GetOrderById",
            new { id = result.Value!.Id },
            result.Value);
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<List<OrderResponse>>> GetAllOrdersAsync()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdClaim, out var userId))
            return BadRequestProblem(
                "Invalid user ID",
                "USER_INVALID_REQUESTER_ID");
        if (!Enum.TryParse<UserRole>(
                                                             User.FindFirstValue(ClaimTypes.Role),
                                                             out var userRole))
        {
            return ForbiddenProblem(
                "Invalid user role",
                "USER_INVALID_ROLE");        }

        var result = await _orderService.GetAllOrdersAsync(userId, userRole);
        return Ok(result);
    }

    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Client)},{nameof(UserRole.Courier)}")]
    [HttpGet("{id:guid}", Name = "GetOrderById")]
    public async Task<ActionResult<OrderResponse>> GetAsync(Guid id)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (!Enum.TryParse<UserRole>(
                User.FindFirstValue(ClaimTypes.Role),
                out var userRole))
        {
            return ForbiddenProblem(
                "Invalid user role",
                "USER_INVALID_ROLE");        }

        var result = await _orderService.GetByIdAsync(id, userId, userRole);
        return HandleResult(result);
    }

    [HttpPost("{orderId:guid}/take")]
    [Authorize(Roles = nameof(UserRole.Courier))]
    public async Task<ActionResult<OrderResponse>> TakeOrderAsync(Guid orderId)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var courierId))
            return BadRequestProblem(
                "Invalid user ID",
                "USER_INVALID_REQUESTER_ID");
        var result = await _orderService.TakeOrderAsync(orderId, courierId);

        return HandleResult(result);
    }

    [HttpPost("{orderId:guid}/pickup")]
    [Authorize(Roles = nameof(UserRole.Courier))]
    public async Task<ActionResult<OrderResponse>> PickupOrder(Guid orderId)
    {
        if (!Guid.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var courierId))
        {
            return Unauthorized();
        }

        var result = await _orderService.PickupOrderAsync(
            orderId,
            courierId);

        return HandleResult(result);
    }

    [HttpPost("{orderId:guid}/complete")]
    [Authorize(Roles = nameof(UserRole.Courier))]
    public async Task<ActionResult<OrderResponse>> CompleteOrder(
        Guid orderId,
        [FromBody] CompleteOrderRequest request)
    {
        if (!Guid.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var courierId))
        {
            return Unauthorized();
        }

        var result = await _orderService.CompleteOrderAsync(
            orderId,
            courierId,
            request);

        return HandleResult(result);
    }

    [Authorize(Roles = nameof(UserRole.Courier))]
    [HttpGet("available")]
    public async Task<ActionResult<List<OrderResponse>>> GetAvailableOrdersAsync()
    {
        var result = await _orderService.GetAvailableOrdersAsync();
        return Ok(result);
    }

    [HttpPost("{orderId:guid}/cancel")]
    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Client)}")]
    public async Task<ActionResult<OrderResponse>> CancelOrderAsync(Guid orderId)
    {
        if (!Guid.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var userId))
            return Unauthorized();

        if (!Enum.TryParse<UserRole>(
                User.FindFirstValue(ClaimTypes.Role),
                out var userRole))
        {
            return ForbiddenProblem(
                "Invalid user role",
                "USER_INVALID_ROLE");        }

        var result = await _orderService.CancelOrderAsync(
            orderId,
            userId,
            userRole);

        return HandleResult(result);
    }
}
