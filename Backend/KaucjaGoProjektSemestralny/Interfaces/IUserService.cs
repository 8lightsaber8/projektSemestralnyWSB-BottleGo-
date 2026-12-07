using KaucjaGoProjektSemestralny.Dtos;
using KaucjaGoProjektSemestralny.Dtos.Auth;

namespace KaucjaGoProjektSemestralny.Interfaces;

public interface IUserService
{
    Task<UserResponse?> GetByIdAsync(Guid id);
    Task<RegisterResponse> RegisterAsync(RegisterRequest request);
    Task<LoginResponse> LoginAsync(LoginRequest request);
}
