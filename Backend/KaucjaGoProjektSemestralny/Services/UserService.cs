using KaucjaGoProjektSemestralny.Interfaces;
using KaucjaGoProjektSemestralny.Entities;
using KaucjaGoProjektSemestralny.Dtos;
using KaucjaGoProjektSemestralny.Dtos.Auth;
using KaucjaGoProjektSemestralny.Enums;
using KaucjaGoProjektSemestralny.Exceptions;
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

    public async Task<UserResponse?> GetByIdAsync(Guid id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        return user is null ? null : MapToDto(user);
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

    public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
    {
        var exists = await _userRepository.GetByEmailAsync(request.Email.Trim().ToLower());
        if (exists is not null)
            throw new EmailAlreadyExistsException("Email already exists");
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
        return MapToDtoRegisterResponse(user);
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
