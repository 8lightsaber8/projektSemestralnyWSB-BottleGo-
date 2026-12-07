using KaucjaGoProjektSemestralny.Dtos.Tariffs;
using KaucjaGoProjektSemestralny.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KaucjaGoProjektSemestralny.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TariffController : ApiControllerBase
{
    private readonly ITariffService _tariffService;

    public TariffController(ITariffService tariffService) =>
        _tariffService = tariffService;

    [HttpPost]
    public async Task<ActionResult<TariffResponse>> CreateAsync([FromBody] CreateTariffRequest request)
    {
        var dto = await _tariffService.CreateAsync(request);
        return CreatedAtAction(nameof(GetAsync), new { id = dto.Id }, dto);
    }

    [HttpGet("{id:guid}"), ActionName("GetAsync")]
    public async Task<ActionResult<TariffResponse>> GetAsync(Guid id)
    {
        var dto = await _tariffService.GetByIdAsync(id);
        return dto == null ? NotFoundProblem("Tariff not found") : Ok(dto);
    }

    [HttpGet]
    public async Task<ActionResult<List<TariffResponse>>> GetAllAsync()
    {
        var dto = await _tariffService.GetAllTariffsAsync();
        return Ok(dto);
    }
}
