using KaucjaGoProjektSemestralny.Interfaces;
using KaucjaGoProjektSemestralny.Entities;
using KaucjaGoProjektSemestralny.Dtos;
using KaucjaGoProjektSemestralny.Dtos.Auth;
using KaucjaGoProjektSemestralny.Enums;
using KaucjaGoProjektSemestralny.Exceptions;
using KaucjaGoProjektSemestralny.Common.Results;
using Microsoft.AspNetCore.Identity;

namespace KaucjaGoProjektSemestralny.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly ITokenService _tokenService;

    public UserService(
        IUserRepository userRepository,
        IPasswordHasher<User> passwordHasher,
        ITokenService tokenService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<Result<UserResponse>> GetByIdAsync(
        Guid id,
        Guid requesterId,
        UserRole requesterRole)
    {
        if (id == Guid.Empty)
        {
            return Result<UserResponse>.Failure(
                ResultStatus.InvalidRequest,
                "Invalid user id.",
                "USER_INVALID_ID");
        }

        if (requesterId == Guid.Empty)
        {
            return Result<UserResponse>.Failure(
                ResultStatus.InvalidRequest,
                "Invalid requester id.",
                "USER_INVALID_REQUESTER_ID");
        }

        var user = await _userRepository.GetByIdAsync(id);

        if (user is null)
        {
            return Result<UserResponse>.Failure(
                ResultStatus.NotFound,
                "User not found.",
                "USER_NOT_FOUND");
        }

        if (requesterRole != UserRole.Admin && requesterId != id)
        {
            return Result<UserResponse>.Failure(
                ResultStatus.Forbidden,
                "You cannot access another user's data.",
                "USER_ACCESS_FORBIDDEN");
        }

        return Result<UserResponse>.Success(MapToDto(user));
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var user = await _userRepository.GetByEmailAsync(normalizedEmail);

        if (user is null)
            return Result<AuthResponse>.Failure(ResultStatus.InvalidRequest, "Invalid email or password.", "INVALID_CREDENTIALS");

        var verificationResult = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password);

        if (verificationResult == PasswordVerificationResult.Failed)
            return Result<AuthResponse>.Failure(ResultStatus.InvalidRequest, "Invalid credentials.", "INVALID_CREDENTIALS");

        var (token, expiresAt) = _tokenService.GenerateToken(
            user.Id,
            user.Email,
            user.Role);

        var response = new AuthResponse(
            token,
            expiresAt,
            MapToDto(user));
        return Result<AuthResponse>.Success(response);
    }

    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var existingUser = await _userRepository.GetByEmailAsync(normalizedEmail);

        if (existingUser is not null)
        {
            return Result<AuthResponse>.Failure(
                ResultStatus.Conflict,
                "Email already exists.",
                "USER_EMAIL_ALREADY_EXISTS");
        }

        if (request.Role is not (UserRole.Client or UserRole.Courier))
        {
            return Result<AuthResponse>.Failure(
                ResultStatus.InvalidRequest,
                "Invalid user role.",
                "USER_INVALID_ROLE");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = normalizedEmail,
            PhoneNumber = request.PhoneNumber,
            Role = request.Role.Value
        };

        user.PasswordHash = _passwordHasher.HashPassword(
            user,
            request.Password);

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        var (token, expiresAt) = _tokenService.GenerateToken(
            user.Id,
            user.Email,
            user.Role);

        var response = new AuthResponse(
            token,
            expiresAt,
            MapToDto(user));

        return Result<AuthResponse>.Success(response);
    }

    private static UserResponse MapToDto(User user)
    {
        return new UserResponse(
            user.Id,
            user.Email,
            user.FirstName,
            user.LastName,
            user.PhoneNumber,
            user.Role,
            user.CreatedAt);
    }
}
