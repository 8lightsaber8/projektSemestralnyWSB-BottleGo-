using KaucjaGoProjektSemestralny.Dtos.Orders;
using KaucjaGoProjektSemestralny.Dtos.OrderItems;
using KaucjaGoProjektSemestralny.Dtos;
using KaucjaGoProjektSemestralny.Exceptions;
using KaucjaGoProjektSemestralny.Interfaces;
using KaucjaGoProjektSemestralny.Dtos.Pickup;
using Microsoft.AspNetCore.Mvc;

namespace KaucjaGoProjektSemestralny.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ApiControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService) =>
        _orderService = orderService;

    [HttpPost]
    public async Task<ActionResult<OrderResponse>> CreateAsync(
        [FromBody] CreateOrderRequest request,
        Guid clientId)
    {
        var dto = await _orderService.CreateAsync(request, clientId);
        return CreatedAtRoute(nameof(GetAsync), new { id = dto.Id }, dto);
    }

    [HttpGet]
    public async Task<ActionResult<List<OrderResponse>>> GetAllOrdersAsync()
    {
        var result = await _orderService.GetAllOrdersAsync();
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrderResponse>> GetAsync(Guid id)
    {
        var dto = await _orderService.GetByIdAsync(id);
        return dto is null ? NotFoundProblem("Order not found") : Ok(dto);
    }

    [HttpPost("{orderId:guid}/assign")]
    public async Task<ActionResult<OrderResponse>> AssignAsync(
        Guid orderId,
        [FromBody] AssignOrderRequest request)
    {
        try
        {
            var dto = await _orderService.AssignCourierAsync(orderId, request.CourierId);
            return dto is null
                ? NotFoundProblem("Order or courier not found")
                : Ok(dto);
        }
        catch (OrderConflictException ex)
        {
            return ConflictProblem(ex.Message);
        }
        catch (CourierRoleException ex)
        {
            return Problem(statusCode: 403, title: "You do not have permission", detail: ex.Message);
        }
    }

    [HttpPost("{orderId:guid}/pickup")]
    public async Task<ActionResult<OrderResponse?>> PickupAsync(
        Guid orderId,
        [FromBody] PickupOrderRequest request)
    {
        try
        {
            var dto = await _orderService.PickupOrderAsync(orderId, request);
            return dto is NotFoundException
                ? NotFoundProblem("Order or courier not found")
                : Ok(dto);
        }
        catch (OrderConflictException ex)
        {
            return ConflictProblem(ex.Message);
        }
        catch (CourierRoleException ex)
        {
            return Problem(statusCode: 403, title: "You do not have permission", detail: ex.Message);
        }
        catch (WrongCourierException ex)
        {
            return Problem(statusCode: 403, title: "This is not your order", detail: ex.Message);
        }
    }

    [HttpPost("{orderId:guid}/complete")]
    public async Task<ActionResult<OrderResponse>> CompleteAsync(
        Guid orderId,
        [FromQuery] Guid courierId)
    {
        try
        {
            var dto = await _orderService.CompleteOrderAsync(orderId, courierId);
            return dto is null
                ? NotFoundProblem("Order or courier not found")
                : Ok(dto);
        }
        catch (OrderConflictException ex)
        {
            return ConflictProblem(ex.Message);
        }
        catch (CourierRoleException ex)
        {
            return Problem(statusCode: 403, title: "You do not have permission", detail: ex.Message);
        }
        catch (WrongCourierException ex)
        {
            return Problem(statusCode: 403, title: "This is not your order", detail: ex.Message);
        }
        catch (NotFoundException ex)
        {
            return NotFoundProblem(ex.Message);
        }

    }
}
