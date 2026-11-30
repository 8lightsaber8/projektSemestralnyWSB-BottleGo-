using KaucjaGoProjektSemestralny.Contracts.Orders;
using KaucjaGoProjektSemestralny.Dtos;
using KaucjaGoProjektSemestralny.Exceptions;
using KaucjaGoProjektSemestralny.Interfaces;
using Microsoft.AspNetCore.Mvc;
using KaucjaGoProjektSemestralny.Exceptions;

namespace KaucjaGoProjektSemestralny.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ApiControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService) =>
        _orderService = orderService;

    [HttpPost]
    public async Task<ActionResult<OrderResponse>> Create(
        [FromBody] CreateOrderRequest request,
        [FromQuery] Guid clientId)
    {
        var dto = await _orderService.CreateAsync(request, clientId);
        return CreatedAtAction(nameof(GetAsync), new { id = dto.Id }, dto);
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
        AssignOrderRequest request)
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
            return BadRequestProblem(ex.Message);
        }
        catch (CourierRoleException ex)
        {
            return ConflictProblem(ex.Message);
        }
    }
}
