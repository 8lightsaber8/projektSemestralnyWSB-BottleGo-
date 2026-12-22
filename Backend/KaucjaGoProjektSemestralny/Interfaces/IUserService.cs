using KaucjaGoProjektSemestralny.Dtos;
using KaucjaGoProjektSemestralny.Common.Results;
using KaucjaGoProjektSemestralny.Enums;
using KaucjaGoProjektSemestralny.Dtos.Auth;

namespace KaucjaGoProjektSemestralny.Interfaces;

public interface IUserService
{
    Task<Result<UserResponse>> GetByIdAsync(
        Guid id,
        Guid requesterId,
        UserRole requesterRole);    Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request);
    Task<Result<AuthResponse>> LoginAsync(LoginRequest request);

}
