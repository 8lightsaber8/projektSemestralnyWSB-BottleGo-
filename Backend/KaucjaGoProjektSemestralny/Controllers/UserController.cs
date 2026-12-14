using System.Security.Claims;
using KaucjaGoProjektSemestralny.Enums;
using KaucjaGoProjektSemestralny.Interfaces;
using Microsoft.AspNetCore.Mvc;
using KaucjaGoProjektSemestralny.Dtos;
using Microsoft.AspNetCore.Authorization;

namespace KaucjaGoProjektSemestralny.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ApiControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService) =>
        _userService = userService;

    [Authorize]
    [HttpGet]
    [Route("/api/users/{id:Guid}")]
    public async Task<ActionResult<UserResponse>> GetUserAsync(Guid id)
    {
        if (!Guid.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var userId))
            return Unauthorized();
        var roleClaim = User.FindFirstValue(ClaimTypes.Role);

        if (!Enum.TryParse<UserRole>(roleClaim, out var userRole)
            || !Enum.IsDefined(userRole))
            return ForbiddenProblem("Invalid user role");
        var result = await _userService.GetByIdAsync(id, userId, userRole);
        return HandleResult(result);
    }
}
