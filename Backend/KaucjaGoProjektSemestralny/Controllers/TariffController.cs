using KaucjaGoProjektSemestralny.Dtos.Tariffs;
using KaucjaGoProjektSemestralny.Enums;
using KaucjaGoProjektSemestralny.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KaucjaGoProjektSemestralny.Controllers;

[ApiController]
[Route("api/tariffs")]
public class TariffController : ApiControllerBase
{
    private readonly ITariffService _tariffService;

    public TariffController(ITariffService tariffService) =>
        _tariffService = tariffService;

    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPost]
    public async Task<ActionResult<TariffResponse>> CreateAsync([FromBody] CreateTariffRequest request)
    {
        var result = await _tariffService.CreateAsync(request);
        if(!result.IsSuccess)
            return HandleResult(result);

        return CreatedAtRoute("GetTariffById", new { id = result.Value!.Id }, result.Value);
    }
    [AllowAnonymous]
    [HttpGet("{id:guid}", Name = "GetTariffById")]
    public async Task<ActionResult<TariffResponse>> GetAsync(Guid id)
    {
        var result = await _tariffService.GetByIdAsync(id);
        return HandleResult(result);
    }
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<List<TariffResponse>>> GetAllAsync()
    {
        var result = await _tariffService.GetAllTariffsAsync();
        return Ok(result);
    }
}
