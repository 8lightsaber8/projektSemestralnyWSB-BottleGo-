using KaucjaGoProjektSemestralny.Entities;
using KaucjaGoProjektSemestralny.Services;
using KaucjaGoProjektSemestralny.Interfaces;
using KaucjaGoProjektSemestralny.Contracts.Orders;
using Microsoft.AspNetCore.Mvc;
using KaucjaGoProjektSemestralny.Dtos;
namespace KaucjaGoProjektSemestralny.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ApiControllerBase
{
    private readonly IUserService _userService;
    public  UserController(IUserService userService) =>
        _userService = userService;

    [HttpGet]
    [Route("/api/users/{id:Guid}")]
    public async Task<ActionResult<UserResponse>> GetUserAsync(Guid id)
    {
        var dto = await _userService.GetByIdAsync(id);
        return dto is null ? NotFoundProblem("User not found") : Ok(dto);
    }
}
