using KaucjaGoProjektSemestralny.Enums;
namespace KaucjaGoProjektSemestralny.Dtos.Auth;

public record LoginResponse(
    string Token,
    Guid UserId,
    string Email,
    UserRole Role
);
