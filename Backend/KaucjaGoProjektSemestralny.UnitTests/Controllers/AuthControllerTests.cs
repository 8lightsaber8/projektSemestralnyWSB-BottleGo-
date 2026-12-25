using KaucjaGoProjektSemestralny.Dtos.Auth;
using KaucjaGoProjektSemestralny.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using KaucjaGoProjektSemestralny.Controllers;
using KaucjaGoProjektSemestralny.Common.Results;
using KaucjaGoProjektSemestralny.Dtos;
using KaucjaGoProjektSemestralny.Enums;
using Microsoft.AspNetCore.Http;
using Moq;

namespace KaucjaGoProjektSemestralny.UnitTests.Controllers;

public class AuthControllerTests
{
    private readonly AuthController _authController;
    private readonly Mock<IUserService> _userServiceMock;

    public AuthControllerTests()
    {
        _userServiceMock = new Mock<IUserService>();
        _authController = new AuthController(_userServiceMock.Object);
    }

    private static Result<AuthResponse> CreateSuccessResult(
        AuthResponse response)
        => Result<AuthResponse>.Success(response);

    private static Result<AuthResponse> CreateFailureResult(ResultStatus status, string error, string code) =>
        Result<AuthResponse>.Failure(status, error, code);

    private void SetClaims(IEnumerable<Claim> claims)
    {
        var identity = new ClaimsIdentity(claims, "Test");

        _authController.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            }
        };
    }

    private void SetUserWithInvalidId(UserRole role)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, "invalid-guid"),
            new(ClaimTypes.Role, role.ToString())
        };

        SetClaims(claims);
    }

    private void SetUserWithInvalidRole(Guid userId)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Role, "InvalidRole")
        };

        SetClaims(claims);
    }
    private void SetUser(Guid userId, UserRole role)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Role, role.ToString())
        };

        SetClaims(claims);
    }

    private static RegisterRequest CreateRegisterRequest()
    {
        return new RegisterRequest(
            "test@example.com",
            "Password123!",
            "John",
            "Doe",
            "123456789",
            UserRole.Client);
    }
    private static LoginRequest CreateLoginRequest(
        string email = "test@example.com",
        string password = "Password123!")
    {
        return new LoginRequest(email, password);
    }
    private void SetUserWithoutId(UserRole role)
    {
        SetClaims(new[]
        {
            new Claim(ClaimTypes.Role, role.ToString())
        });
    }

    private void SetUserWithoutRole(Guid userId)
    {
        SetClaims(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString())
        });
    }
    private static UserResponse CreateUserResponse()
    {
        return new UserResponse(
            Guid.NewGuid(),
            "test@example.com",
            "John",
            "Doe",
            "123456789",
            UserRole.Client,
            DateTime.UtcNow);
    }

    private static AuthResponse CreateAuthResponse()
    {
        return new AuthResponse(
            "test-jwt-token",
            DateTime.UtcNow.AddHours(1),
            CreateUserResponse());
    }

    [Fact]
    public async Task Login_WhenCredentialsAreValid_ReturnsOk()
    {
        var loginRequest = CreateLoginRequest();
        var authResponse = CreateAuthResponse();

        _userServiceMock
            .Setup(x => x.LoginAsync(loginRequest))
            .ReturnsAsync(Result<AuthResponse>.Success(authResponse));
        var loginResult = await _authController.Login(loginRequest);

        Assert.NotNull(loginResult.Result);

        var okResult = Assert.IsType<OkObjectResult>(loginResult.Result);

        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
        Assert.Same(authResponse, okResult.Value);
        _userServiceMock.Verify(
            x => x.LoginAsync(loginRequest),
            Times.Once);
    }

    [Fact]
    public async Task Login_WhenEmailDoesNotExist_ReturnsBadRequest()
    {
        var loginRequest = CreateLoginRequest();
        _userServiceMock
            .Setup(x => x.LoginAsync(loginRequest))
            .ReturnsAsync(Result<AuthResponse>.Failure(ResultStatus.InvalidRequest, "Bad Request", "EMAIL_DOES_NOT_EXIST"));
        var loginResult = await _authController.Login(loginRequest);
        Assert.NotNull(loginResult.Result);
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(loginResult.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequestResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(badRequestResult.Value);
        Assert.Equal("Bad Request", problem.Detail);
        Assert.Equal("EMAIL_DOES_NOT_EXIST", problem.Code);
        _userServiceMock.Verify(
            x => x.LoginAsync(loginRequest),
            Times.Once);
    }

    [Fact]
    public async Task Login_WhenPasswordIsIncorrect_ReturnsBadRequest()
    {
        var loginRequest = CreateLoginRequest();
        _userServiceMock
            .Setup(x => x.LoginAsync(loginRequest))
            .ReturnsAsync(Result<AuthResponse>.Failure(ResultStatus.InvalidRequest, "Bad Request", "INCORRECT_PASSWORD"));
        var loginResult = await _authController.Login(loginRequest);
        Assert.NotNull(loginResult.Result);
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(loginResult.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequestResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(badRequestResult.Value);
        Assert.Equal("Bad Request", problem.Detail);
        Assert.Equal("INCORRECT_PASSWORD", problem.Code);
        _userServiceMock.Verify(
            x => x.LoginAsync(loginRequest),
            Times.Once);
    }

    [Fact]
    public async Task Register_WhenRegistrationIsSuccessful_ReturnsCreated()
    {
        var registerRequest = CreateRegisterRequest();
        _userServiceMock
            .Setup(x => x.RegisterAsync(registerRequest))
            .ReturnsAsync(Result<AuthResponse>.Success(CreateAuthResponse()));
        var registerResult = await _authController.Register(registerRequest);
        Assert.NotNull(registerResult.Result);
        var createdResult = Assert.IsType<ObjectResult>(registerResult.Result);
        Assert.Equal(StatusCodes.Status201Created, createdResult.StatusCode);
        _userServiceMock.Verify(
            x => x.RegisterAsync(registerRequest),
            Times.Once);
    }

    [Fact]
    public async Task Register_WhenEmailAlreadyExists_ReturnsConflict()
    {
        var registerRequest = CreateRegisterRequest();
        _userServiceMock
            .Setup(x => x.RegisterAsync(registerRequest))
            .ReturnsAsync(Result<AuthResponse>.Failure(ResultStatus.Conflict, "Conflict", "EMAIL_ALREADY_EXISTS"));
        var registerResult = await _authController.Register(registerRequest);
        Assert.NotNull(registerResult.Result);
        var conflictResult = Assert.IsType<ConflictObjectResult>(registerResult.Result);
        Assert.Equal(StatusCodes.Status409Conflict, conflictResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(conflictResult.Value);
        Assert.Equal("Conflict", problem.Detail);
        Assert.Equal("EMAIL_ALREADY_EXISTS", problem.Code);
        _userServiceMock.Verify(
            x => x.RegisterAsync(registerRequest),
            Times.Once);
    }

    [Fact]
    public async Task Register_WhenRoleIsInvalid_ReturnsBadRequest()
    {
        var registerRequest = CreateRegisterRequest();
        _userServiceMock
            .Setup(x => x.RegisterAsync(registerRequest))
            .ReturnsAsync(Result<AuthResponse>.Failure(ResultStatus.InvalidRequest, "Bad Request", "INVALID_ROLE"));
        var registerResult = await _authController.Register(registerRequest);
        Assert.NotNull(registerResult.Result);
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(registerResult.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequestResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(badRequestResult.Value);
        Assert.Equal("Bad Request", problem.Detail);
        Assert.Equal("INVALID_ROLE", problem.Code);
        _userServiceMock.Verify(
            x => x.RegisterAsync(registerRequest),
            Times.Once);
    }

    [Fact]
    public async Task GetMeAsync_WhenUserExists_ReturnsOk()
    {
        var userId = Guid.NewGuid();
        var userRole = UserRole.Client;
        var userResponse = CreateUserResponse();

        SetUser(userId, userRole);

        _userServiceMock
            .Setup(x => x.GetByIdAsync(
                userId,
                userId,
                userRole))
            .ReturnsAsync(Result<UserResponse>.Success(userResponse));

        var result = await _authController.GetMeAsync();

        Assert.NotNull(result.Result);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);

        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
        Assert.Same(userResponse, okResult.Value);

        _userServiceMock.Verify(
            x => x.GetByIdAsync(userId, userId, userRole),
            Times.Once);
    }

    [Fact]
    public async Task GetMeAsync_WhenUserDoesNotExist_ReturnsNotFound()
    {
        var userId = Guid.NewGuid();
        var userRole = UserRole.Client;
        SetUser(userId, userRole);
        _userServiceMock
            .Setup(x => x.GetByIdAsync(userId, userId, userRole))
            .ReturnsAsync(Result<UserResponse>.Failure(
                ResultStatus.NotFound,
                "User not found",
                "USER_NOT_FOUND"));
        var result = await _authController.GetMeAsync();
        Assert.NotNull(result.Result);
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status404NotFound, notFoundResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(notFoundResult.Value);
        Assert.Equal("User not found", problem.Detail);
        Assert.Equal("USER_NOT_FOUND", problem.Code);
        _userServiceMock.Verify(
            x => x.GetByIdAsync(userId, userId, userRole),
            Times.Once);
    }

    [Fact]
    public async Task GetMeAsync_WhenUserServiceReturnsForbidden_ReturnsForbidden()
    {
        var userId = Guid.NewGuid();
        var userRole = UserRole.Client;
        SetUser(userId, userRole);
        _userServiceMock
            .Setup(x => x.GetByIdAsync(userId, userId, userRole))
            .ReturnsAsync(Result<UserResponse>.Failure(ResultStatus.Forbidden, "Forbidden", "FORBIDDEN"));
        var result = await _authController.GetMeAsync();
        Assert.NotNull(result.Result);
        var forbiddenObjectResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status403Forbidden, forbiddenObjectResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(forbiddenObjectResult.Value);
        Assert.Equal("Forbidden", problem.Detail);
        Assert.Equal("FORBIDDEN", problem.Code);
        _userServiceMock.Verify(
            x => x.GetByIdAsync(userId, userId, userRole),
            Times.Once);
    }

    [Fact]
    public async Task GetMeAsync_WhenUserIdClaimIsMissing_ReturnsUnauthorized()
    {
        var userRole = UserRole.Client;
        SetUserWithoutId(userRole);
        var result =  await _authController.GetMeAsync();
        Assert.NotNull(result.Result);
        var unauthorizedResult = Assert.IsType<UnauthorizedResult>(result.Result);
        Assert.Equal(StatusCodes.Status401Unauthorized, unauthorizedResult.StatusCode);
        _userServiceMock.Verify(
            x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<UserRole>()),
            Times.Never);
    }

    [Fact]
    public async Task GetMeAsync_WhenUserIdClaimIsMalformed_ReturnsUnauthorized()
    {
        var userRole = UserRole.Client;
        SetUserWithInvalidId(userRole);
        var result =  await _authController.GetMeAsync();
        Assert.NotNull(result.Result);
        var unauthorizedResult = Assert.IsType<UnauthorizedResult>(result.Result);
        Assert.Equal(StatusCodes.Status401Unauthorized, unauthorizedResult.StatusCode);
        _userServiceMock.Verify(
            x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<Guid>(), It.IsAny<UserRole>()),
            Times.Never);
    }

    [Fact]
    public async Task GetMeAsync_WhenRoleClaimIsMissing_ReturnsForbidden()
    {
        var userId = Guid.NewGuid();
        SetUserWithoutRole(userId);
        var result =  await _authController.GetMeAsync();
        Assert.NotNull(result.Result);
        var forbiddenObjectResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status403Forbidden, forbiddenObjectResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(forbiddenObjectResult.Value);
        Assert.Equal("Forbidden", problem.Title);
        Assert.Equal("USER_INVALID_ROLE", problem.Code);
        _userServiceMock.Verify(
            x => x.GetByIdAsync(userId, userId, It.IsAny<UserRole>()),
            Times.Never);
    }

    [Fact]
    public async Task GetMeAsync_WhenRoleClaimIsInvalid_ReturnsForbidden()
    {
        var userId = Guid.NewGuid();
        SetUserWithInvalidRole(userId);
        var result =  await _authController.GetMeAsync();
        Assert.NotNull(result.Result);
        var forbiddenObjectResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status403Forbidden, forbiddenObjectResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(forbiddenObjectResult.Value);
        Assert.Equal("Forbidden", problem.Title);
        Assert.Equal("USER_INVALID_ROLE", problem.Code);
        _userServiceMock.Verify(
            x => x.GetByIdAsync(userId, userId, It.IsAny<UserRole>()),
            Times.Never);
    }
}
