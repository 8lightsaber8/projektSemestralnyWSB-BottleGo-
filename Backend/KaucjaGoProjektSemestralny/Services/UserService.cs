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

    public UserService(IUserRepository userRepository, IPasswordHasher<User> passwordHasher, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<Result<UserResponse>> GetByIdAsync(Guid id,Guid requesterId, UserRole requesterRole)
    {
        if (id == Guid.Empty)
            return Result<UserResponse>.Failure(ResultStatus.InvalidRequest, "Invalid id");
        if (requesterId == Guid.Empty)
            return Result<UserResponse>.Failure(ResultStatus.InvalidRequest, "Invalid id from request");
        var user = await _userRepository.GetByIdAsync(id);
        if (user is null)
            return Result<UserResponse>.Failure(ResultStatus.NotFound, "User not found");
        if (requesterRole != UserRole.Admin && requesterId != id)
            return Result<UserResponse>.Failure(ResultStatus.Forbidden, "Forbidden");
        return Result<UserResponse>.Success(MapToDto(user));
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(normalizedEmail);
        if (user is null)
            throw new InvalidCredentialsException("Invalid email or password");
        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
            throw new InvalidCredentialsException("Invalid email or password");
        var token = _tokenService.GenerateToken(user.Id, user.Email, user.Role);
        return new LoginResponse(token, user.Id, user.Email, user.Role);
    }

    public async Task<Result<RegisterResponse>> RegisterAsync(RegisterRequest request)
    {
        var exists = await _userRepository.GetByEmailAsync(request.Email.Trim().ToLowerInvariant());
        if (exists is not null)
            return Result<RegisterResponse>.Failure(ResultStatus.Conflict, "Email already exists");
        var user = new User
        {
            Id = Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email.Trim().ToLowerInvariant(),
            PhoneNumber = request.PhoneNumber,
        };
        var password = _passwordHasher.HashPassword(user, request.Password);
        user.Role = UserRole.Client;
        user.PasswordHash = password;
        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();
        return Result<RegisterResponse>.Success(MapToDtoRegisterResponse(user));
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

    private static RegisterResponse MapToDtoRegisterResponse(User user)
    {
        return new RegisterResponse(
            user.Id,
            user.Email,
            user.FirstName,
            user.LastName,
            user.PhoneNumber,
            user.Role);
    }
}
