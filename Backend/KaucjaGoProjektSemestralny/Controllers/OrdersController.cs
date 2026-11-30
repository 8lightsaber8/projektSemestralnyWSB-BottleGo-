using KaucjaGoProjektSemestralny.Entities;
using KaucjaGoProjektSemestralny.Services;
using KaucjaGoProjektSemestralny.Interfaces;
using KaucjaGoProjektSemestralny.Contracts.Orders;
using Microsoft.AspNetCore.Mvc;
using KaucjaGoProjektSemestralny.Dtos;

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
        return CreatedAtAction(nameof(Get), new { id = dto.Id }, dto);
        
    }

    [HttpGet]
    public async Task<ActionResult<List<OrderResponse>>> GetAllOrdersAsync()
    {
        var result = await _orderService.GetAllOrdersAsync();
        return Ok(result);
    }
    
    [HttpGet]
    [Route("/api/orders/{id:guid}")]
    public async Task<ActionResult<OrderResponse>> Get(Guid id)
    {
        var dto = await _orderService.GetByIdAsync(id);
        return dto is null ? NotFoundProblem("Order not found") : Ok(dto);
    }
}