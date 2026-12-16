using KaucjaGoProjektSemestralny.Dtos.Orders;
using KaucjaGoProjektSemestralny.Dtos.OrderItems;
using KaucjaGoProjektSemestralny.Dtos;
using KaucjaGoProjektSemestralny.Exceptions;
using KaucjaGoProjektSemestralny.Interfaces;
using KaucjaGoProjektSemestralny.Common.Results;
using KaucjaGoProjektSemestralny.Dtos.Pickup;
using KaucjaGoProjektSemestralny.Enums;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace KaucjaGoProjektSemestralny.Controllers;

[ApiController]
[Route("api/[controller]")]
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
            return BadRequestProblem("Invalid user ID");        if (!Enum.TryParse<UserRole>(
                                                                        User.FindFirstValue(ClaimTypes.Role),
                                                                        out var userRole))
        {
            return ForbiddenProblem("Invalid user role");
        }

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
            return ForbiddenProblem("Invalid user role");
        }
        var result = await _orderService.GetByIdAsync(id, userId, userRole);
        return HandleResult(result);
    }

    [Authorize(Roles = nameof(UserRole.Courier))]
    [HttpPost("{orderId:guid}/assign")]
    public async Task<ActionResult<OrderResponse>> TakeOrderAsync(Guid orderId)
    {
        var courierId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _orderService.TakeOrderAsync(orderId, courierId);
        return HandleResult(result);
    }

    [Authorize(Roles = nameof(UserRole.Courier))]
    [HttpPost("{orderId:guid}/pickup")]
    public async Task<ActionResult<OrderResponse>> PickupAsync(
        Guid orderId,
        [FromBody] PickupOrderRequest request)
    {
            var courierId = Guid.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await _orderService.PickupOrderAsync(
                orderId, courierId, request);
            return HandleResult(result);

    }

    [Authorize(Roles = nameof(UserRole.Courier))]
    [HttpPost("{orderId:guid}/complete")]
    public async Task<ActionResult<OrderResponse>> CompleteAsync(
        Guid orderId
    )
    {
            var courierId = Guid.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _orderService.CompleteOrderAsync(orderId, courierId);
            return HandleResult(result);
    }

    [Authorize(Roles = nameof(UserRole.Courier))]
    [HttpGet("available-orders")]
    public async Task<ActionResult<List<OrderResponse>>> GetAvailableOrdersAsync()
    {
        var result = await _orderService.GetAvailableOrdersAsync();
        return Ok(result);
    }
}
