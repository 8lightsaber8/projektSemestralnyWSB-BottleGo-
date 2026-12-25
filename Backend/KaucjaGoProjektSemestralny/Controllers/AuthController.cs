using KaucjaGoProjektSemestralny.Dtos.Auth;
using KaucjaGoProjektSemestralny.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using KaucjaGoProjektSemestralny.Dtos;
using KaucjaGoProjektSemestralny.Enums;
using Microsoft.AspNetCore.Authorization;

namespace KaucjaGoProjektSemestralny.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ApiControllerBase
{
    private readonly IUserService _userService;

    public AuthController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(
        [FromBody] LoginRequest request)
    {
        var result = await _userService.LoginAsync(request);

        if (!result.IsSuccess)
            return HandleResult(result);

        return Ok(result.Value);
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(
        [FromBody] RegisterRequest request)
    {
        var result = await _userService.RegisterAsync(request);

        if (!result.IsSuccess)
            return HandleResult(result);

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }
    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UserResponse>> GetMeAsync()
    {
        if (!Guid.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var userId))
            return Unauthorized();

        if (!Enum.TryParse<UserRole>(
                User.FindFirstValue(ClaimTypes.Role),
                out var userRole)
            || !Enum.IsDefined(userRole))
        {
            return ForbiddenProblem(
                "Invalid user role",
                "USER_INVALID_ROLE");
        }

        var result = await _userService.GetByIdAsync(
            userId,
            userId,
            userRole);
        foreach (var claim in User.Claims)
        {
            Console.WriteLine($"{claim.Type}: {claim.Value}");
        }
        return HandleResult(result);
    }
}
