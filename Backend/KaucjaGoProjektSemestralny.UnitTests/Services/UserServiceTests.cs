using KaucjaGoProjektSemestralny.Entities;
using KaucjaGoProjektSemestralny.Services;
using KaucjaGoProjektSemestralny.Interfaces;
using KaucjaGoProjektSemestralny.Common.Results;
using KaucjaGoProjektSemestralny.Dtos.Auth;
using KaucjaGoProjektSemestralny.Enums;
using KaucjaGoProjektSemestralny.Exceptions;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace KaucjaGoProjektSemestralny.UnitTests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _repositoryMock;
    private readonly UserService _userService;
    private readonly Mock<IPasswordHasher<User>> _passwordHasherMock;
    private readonly Mock<ITokenService> _tokenServiceMock;

    public UserServiceTests()
    {
        _repositoryMock = new Mock<IUserRepository>();
        _passwordHasherMock = new Mock<IPasswordHasher<User>>();
        _tokenServiceMock = new Mock<ITokenService>();
        _userService = new UserService(
            _repositoryMock.Object, _passwordHasherMock.Object, _tokenServiceMock.Object);
    }

    [Fact]
    public async Task GetById_WhenUserExists_ReturnsUser()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "user@test.com"
        };

        var requester = new User
        {
            Id = Guid.NewGuid(),
            Email = "requester@test.com",
            Role = UserRole.Admin
        };
        _repositoryMock
            .Setup(x => x.GetByIdAsync(user.Id))
            .ReturnsAsync(user);
        var result = await _userService.GetByIdAsync(user.Id, requester.Id, requester.Role);
        Assert.NotNull(result);
        Assert.Equal(ResultStatus.Success, result.Status);
        _repositoryMock.Verify(x => x.GetByIdAsync(user.Id), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WhenUserDoesNotExist_ReturnsNotFound()
    {
        var userId = Guid.NewGuid();
        var requester = new User
        {
            Id = Guid.NewGuid(),
            Email = "requester@test.com"
        };
        _repositoryMock
            .Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync((User?)null);
        var result = await _userService.GetByIdAsync(userId, requester.Id, requester.Role);
        Assert.Null(result.Value);
        Assert.Equal(ResultStatus.NotFound, result.Status);
        Assert.False(result.IsSuccess);
        _repositoryMock.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WhenIdIsEmpty_ReturnsInvalidRequest()
    {
        var requester = new User();
        var result = await _userService.GetByIdAsync(Guid.Empty, requester.Id, requester.Role);
        Assert.NotNull(result);
        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.False(result.IsSuccess);
        _repositoryMock.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_WhenRequesterIdIsEmpty_ReturnsInvalidRequest()
    {
        var userId = Guid.NewGuid();
        var requester = new User
        {
            Id = Guid.Empty
        };
        var result = await _userService.GetByIdAsync(userId, requester.Id, requester.Role);
        Assert.NotNull(result);
        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.False(result.IsSuccess);
        _repositoryMock.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_WhenRequesterIsNotAdminAndRequestsAnotherUser_ReturnsForbidden()
    {
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Role = UserRole.Courier
        };
        var requester = new User
        {
            Id = Guid.NewGuid(),
            Role = UserRole.Client
        };
        _repositoryMock
            .Setup(x => x.GetByIdAsync(userId))
            .ReturnsAsync(user);
        var result = await _userService.GetByIdAsync(userId, requester.Id, requester.Role);
        Assert.NotNull(result);
        Assert.Equal(ResultStatus.Forbidden, result.Status);
        Assert.False(result.IsSuccess);
        _repositoryMock.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WhenRequesterIsAdminAndRequestsAnotherUser_ReturnsUser()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
        };
        var requester = new User
        {
            Id = Guid.NewGuid(),
            Role = UserRole.Admin
        };
        _repositoryMock
            .Setup(x => x.GetByIdAsync(user.Id))
            .ReturnsAsync(user);
        var result = await _userService.GetByIdAsync(user.Id, requester.Id, requester.Role);
        Assert.NotNull(result);
        Assert.Equal(ResultStatus.Success, result.Status);
        _repositoryMock.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WhenRequesterRequestsOwnProfile_ReturnsUser()
    {
        var user = new User { Id = Guid.NewGuid() };
        var requester = new User
        {
            Id = user.Id,
            Role = UserRole.Courier
        };
        _repositoryMock
            .Setup(x => x.GetByIdAsync(requester.Id))
            .ReturnsAsync(requester);
        var result = await _userService.GetByIdAsync(user.Id, requester.Id, requester.Role);
        Assert.NotNull(result);
        Assert.Equal(ResultStatus.Success, result.Status);
        _repositoryMock.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_WhenRequestIsValid_ReturnsCreatedUser()
    {
        User? savedUser = null;
        _repositoryMock
            .Setup(x => x.GetByEmailAsync("user@gmail.com"))
            .ReturnsAsync((User?)null);
        _repositoryMock
            .Setup(x => x.AddAsync(It.IsAny<User>()))
            .Callback<User>(user => savedUser = user)
            .Returns(Task.CompletedTask);
        var request = new RegisterRequest(
            "user@gmail.com",
            "somePassword123",
            "Name",
            "Surname",
            "888-009-888",
            UserRole.Client);
        var hasher = new PasswordHasher<User>();
        var expiresAt = DateTime.UtcNow.AddHours(3);

        _tokenServiceMock
            .Setup(x => x.GenerateToken(
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<UserRole>()))
            .Returns(("test-token", expiresAt));
        _passwordHasherMock
            .Setup(x => x.HashPassword(It.IsAny<User>(), request.Password))
            .Returns((User user, string password) =>
                hasher.HashPassword(user, password));
        var result = await _userService.RegisterAsync(request);
        Assert.Equal(ResultStatus.Success, result.Status);
        Assert.NotNull(savedUser);
        Assert.Equal("Name", savedUser.FirstName);
        Assert.Equal("Surname", savedUser.LastName);
        Assert.Equal("888-009-888", savedUser.PhoneNumber);
        Assert.NotEqual(request.Password, savedUser.PasswordHash);
        Assert.NotNull(result.Value);
        Assert.Equal(savedUser.Id, result.Value.User.Id);
        Assert.Equal(savedUser.Email, result.Value.User.Email);
        Assert.Equal(UserRole.Client, result.Value.User.Role);
        Assert.False(string.IsNullOrWhiteSpace(result.Value.Token));
        Assert.True(result.Value.ExpiresAt > DateTime.UtcNow);
        _repositoryMock.Verify(
            x => x.AddAsync(It.IsAny<User>()),
            Times.Once);
        _repositoryMock.Verify(
            x => x.GetByEmailAsync("user@gmail.com"),
            Times.Once);
        _repositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_WhenEmailAlreadyExists_ReturnsConflict()
    {
        User savedUser = new User { Email = "user@gmail.com" };
        var request = new RegisterRequest(
            "user@gmail.com",
            "somePassword123",
            "Name",
            "Surname",
            "888-009-888",
            UserRole.Client);
        _repositoryMock
            .Setup(x => x.GetByEmailAsync("user@gmail.com"))
            .ReturnsAsync(savedUser);
        var result = await _userService.RegisterAsync(request);
        Assert.Equal(ResultStatus.Conflict, result.Status);
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Never);
        _repositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_NormalizesEmail()
    {
        User? savedUser = null;
        _repositoryMock
            .Setup(x => x.GetByEmailAsync("user@gmail.com"))
            .ReturnsAsync((User?)null);
        _repositoryMock
            .Setup(x => x.AddAsync(It.IsAny<User>()))
            .Callback<User>(user => savedUser = user)
            .Returns(Task.CompletedTask);
        var request = new RegisterRequest(
            "User@Gmail.com",
            "somePassword123",
            "Name",
            "Surname",
            "888-009-888",
            UserRole.Client);
        var result = await _userService.RegisterAsync(request);
        Assert.Equal(ResultStatus.Success, result.Status);
        Assert.NotNull(savedUser);
        Assert.Equal("user@gmail.com", savedUser.Email);
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_WhenRoleIsCourier_AssignsCourierRole()
    {
        User? savedUser = null;
        _repositoryMock
            .Setup(x => x.GetByEmailAsync("user@gmail.com"))
            .ReturnsAsync((User?)null);
        _repositoryMock
            .Setup(x => x.AddAsync(It.IsAny<User>()))
            .Callback<User>(user => savedUser = user)
            .Returns(Task.CompletedTask);
        var request = new RegisterRequest(
            "user@gmail.com",
            "somePassword123",
            "Name",
            "Surname",
            "888-009-888",
            UserRole.Courier);
        var result = await _userService.RegisterAsync(request);
        Assert.Equal(ResultStatus.Success, result.Status);
        Assert.NotNull(savedUser);
        Assert.Equal(UserRole.Courier, savedUser.Role);
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Once);
        _repositoryMock.Verify(
            x => x.GetByEmailAsync("user@gmail.com"),
            Times.Once);
    }

    [Fact]
    public async Task LoginAsync_WhenCredentialsAreValid_ReturnsLoginResponse()
    {
        var request = new LoginRequest("test@gmail.com", "somePassword123");
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Email = "test@gmail.com",
            Role = UserRole.Client
        };
        var hasher = new PasswordHasher<User>();
        user.PasswordHash = hasher.HashPassword(user, request.Password);
        _repositoryMock
            .Setup(x => x.GetByEmailAsync(request.Email))
            .ReturnsAsync(user);
        var expiresAt = DateTime.UtcNow.AddHours(3);

        _tokenServiceMock
            .Setup(x => x.GenerateToken(
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<UserRole>()))
            .Returns(("test-token", expiresAt));
        _passwordHasherMock
            .Setup(x => x.VerifyHashedPassword(
                It.IsAny<User>(),
                It.IsAny<string>(),
                It.IsAny<string>()))
            .Returns((User u, string hash, string password) =>
                hasher.VerifyHashedPassword(u, hash, password));
        var result = await _userService.LoginAsync(request);
        Assert.True(result.IsSuccess);
        Assert.Equal(ResultStatus.Success, result.Status);
        Assert.NotNull(result.Value);

        Assert.False(string.IsNullOrWhiteSpace(result.Value.Token));
        Assert.Equal("test-token", result.Value.Token);
        Assert.Equal(expiresAt, result.Value.ExpiresAt);

        Assert.Equal(user.Id, result.Value.User.Id);
        Assert.Equal(user.Email, result.Value.User.Email);
        Assert.Equal(user.Role, result.Value.User.Role);
        _tokenServiceMock.Verify(
            x => x.GenerateToken(user.Id, user.Email, user.Role),
            Times.Once);
        _repositoryMock.Verify(
            x => x.GetByEmailAsync("test@gmail.com"),
            Times.Once);
        _passwordHasherMock.Verify(
            x => x.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password),
            Times.Once);
    }

    [Fact]
    public async Task LoginAsync_WhenEmailDoesNotExist_ReturnsInvalidRequest()
    {
        var request = new LoginRequest("test@gmail.com", "somePassword123");

        _repositoryMock
            .Setup(x => x.GetByEmailAsync(request.Email))
            .ReturnsAsync((User?)null);

        var result = await _userService.LoginAsync(request);

        Assert.False(result.IsSuccess);
        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("INVALID_CREDENTIALS", result.Code);

        _passwordHasherMock.Verify(
            x => x.VerifyHashedPassword(
                It.IsAny<User>(),
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Never);

        _tokenServiceMock.Verify(
            x => x.GenerateToken(
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<UserRole>()),
            Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WhenPasswordIsIncorrect_ReturnsInvalidRequest()
    {
        var request = new LoginRequest("test@gmail.com", "somePassword123");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@gmail.com",
            Role = UserRole.Client,
            PasswordHash = "some-hash"
        };

        _repositoryMock
            .Setup(x => x.GetByEmailAsync(request.Email))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(x => x.VerifyHashedPassword(
                It.IsAny<User>(),
                It.IsAny<string>(),
                It.IsAny<string>()))
            .Returns(PasswordVerificationResult.Failed);

        var result = await _userService.LoginAsync(request);

        Assert.False(result.IsSuccess);
        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("INVALID_CREDENTIALS", result.Code);

        _passwordHasherMock.Verify(
            x => x.VerifyHashedPassword(
                It.IsAny<User>(),
                It.IsAny<string>(),
                It.IsAny<string>()),
            Times.Once);

        _tokenServiceMock.Verify(
            x => x.GenerateToken(
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<UserRole>()),
            Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_WhenRoleIsAdmin_ReturnsInvalidRequest()
    {
        var request = new RegisterRequest(
            "user@gmail.com",
            "somePassword123",
            "Name",
            "Surname",
            "888-009-888",
            UserRole.Admin);
        var result = await _userService.RegisterAsync(request);
        Assert.False(result.IsSuccess);
        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        _repositoryMock.Verify(
            x => x.AddAsync(It.IsAny<User>()),
            Times.Never);
        _repositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Never);
        _tokenServiceMock.Verify(
            x => x.GenerateToken(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<UserRole>()),
            Times.Never);
    }
    [Fact]
    public async Task LoginAsync_NormalizesEmail()
    {
        var request = new LoginRequest(
            "  User@Gmail.com  ",
            "somePassword123");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "user@gmail.com",
            Role = UserRole.Client,
            PasswordHash = "some-hash"
        };

        _repositoryMock
            .Setup(x => x.GetByEmailAsync("user@gmail.com"))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(x => x.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password))
            .Returns(PasswordVerificationResult.Success);

        _tokenServiceMock
            .Setup(x => x.GenerateToken(
                user.Id,
                user.Email,
                user.Role))
            .Returns(("test-token", DateTime.UtcNow.AddHours(3)));

        var result = await _userService.LoginAsync(request);
        Assert.True(result.IsSuccess);
        Assert.Equal("test-token", result.Value.Token);

        _repositoryMock.Verify(
            x => x.GetByEmailAsync("user@gmail.com"),
            Times.Once);
    }
    [Fact]
    public async Task LoginAsync_WhenPasswordRequiresRehash_ReturnsLoginResponse()
    {
        var request = new LoginRequest("test@gmail.com", "somePassword123");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@gmail.com",
            Role = UserRole.Client,
            PasswordHash = "old-hash"
        };

        var expiresAt = DateTime.UtcNow.AddHours(3);

        _repositoryMock
            .Setup(x => x.GetByEmailAsync(request.Email))
            .ReturnsAsync(user);

        _passwordHasherMock
            .Setup(x => x.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password))
            .Returns(PasswordVerificationResult.SuccessRehashNeeded);

        _tokenServiceMock
            .Setup(x => x.GenerateToken(
                user.Id,
                user.Email,
                user.Role))
            .Returns(("test-token", expiresAt));

        var result = await _userService.LoginAsync(request);

        Assert.Equal("test-token", result.Value.Token);
        Assert.Equal(expiresAt, result.Value.ExpiresAt);
        Assert.Equal(user.Id, result.Value.User.Id);

        _tokenServiceMock.Verify(
            x => x.GenerateToken(user.Id, user.Email, user.Role),
            Times.Once);
    }
    [Fact]
    public async Task RegisterAsync_TrimsAndNormalizesEmail()
    {
        User? savedUser = null;

        _repositoryMock
            .Setup(x => x.GetByEmailAsync("user@gmail.com"))
            .ReturnsAsync((User?)null);

        _repositoryMock
            .Setup(x => x.AddAsync(It.IsAny<User>()))
            .Callback<User>(user => savedUser = user)
            .Returns(Task.CompletedTask);

        _passwordHasherMock
            .Setup(x => x.HashPassword(
                It.IsAny<User>(),
                It.IsAny<string>()))
            .Returns("hashed-password");

        _tokenServiceMock
            .Setup(x => x.GenerateToken(
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<UserRole>()))
            .Returns(("test-token", DateTime.UtcNow.AddHours(3)));

        var request = new RegisterRequest(
            "  User@Gmail.com  ",
            "somePassword123",
            "Name",
            "Surname",
            "888-009-888",
            UserRole.Client);

        var result = await _userService.RegisterAsync(request);

        Assert.Equal(ResultStatus.Success, result.Status);
        Assert.NotNull(savedUser);
        Assert.Equal("user@gmail.com", savedUser.Email);

        _repositoryMock.Verify(
            x => x.GetByEmailAsync("user@gmail.com"),
            Times.Once);
    }
    [Fact]
    public async Task RegisterAsync_HashesPassword()
    {
        User? savedUser = null;

        var request = new RegisterRequest(
            "user@gmail.com",
            "somePassword123",
            "Name",
            "Surname",
            "888-009-888",
            UserRole.Client);

        _repositoryMock
            .Setup(x => x.GetByEmailAsync(request.Email))
            .ReturnsAsync((User?)null);

        _repositoryMock
            .Setup(x => x.AddAsync(It.IsAny<User>()))
            .Callback<User>(user => savedUser = user)
            .Returns(Task.CompletedTask);

        _passwordHasherMock
            .Setup(x => x.HashPassword(
                It.IsAny<User>(),
                request.Password))
            .Returns("hashed-password");

        _tokenServiceMock
            .Setup(x => x.GenerateToken(
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<UserRole>()))
            .Returns(("test-token", DateTime.UtcNow.AddHours(3)));

        var result = await _userService.RegisterAsync(request);

        Assert.Equal(ResultStatus.Success, result.Status);
        Assert.NotNull(savedUser);
        Assert.Equal("hashed-password", savedUser.PasswordHash);

        _passwordHasherMock.Verify(
            x => x.HashPassword(savedUser, request.Password),
            Times.Once);
    }
    [Fact]
    public async Task RegisterAsync_GeneratesTokenWithCorrectUserData()
    {
        User? savedUser = null;

        var request = new RegisterRequest(
            "user@gmail.com",
            "somePassword123",
            "Name",
            "Surname",
            "888-009-888",
            UserRole.Courier);

        _repositoryMock
            .Setup(x => x.GetByEmailAsync(request.Email))
            .ReturnsAsync((User?)null);

        _repositoryMock
            .Setup(x => x.AddAsync(It.IsAny<User>()))
            .Callback<User>(user => savedUser = user)
            .Returns(Task.CompletedTask);

        _passwordHasherMock
            .Setup(x => x.HashPassword(
                It.IsAny<User>(),
                request.Password))
            .Returns("hashed-password");

        _tokenServiceMock
            .Setup(x => x.GenerateToken(
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<UserRole>()))
            .Returns(("test-token", DateTime.UtcNow.AddHours(3)));

        var result = await _userService.RegisterAsync(request);

        Assert.Equal(ResultStatus.Success, result.Status);
        Assert.NotNull(savedUser);

        _tokenServiceMock.Verify(
            x => x.GenerateToken(
                savedUser.Id,
                "user@gmail.com",
                UserRole.Courier),
            Times.Once);

        Assert.Equal("test-token", result.Value!.Token);
    }
}
