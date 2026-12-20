using KaucjaGoProjektSemestralny.Enums;

namespace KaucjaGoProjektSemestralny.Dtos.Auth;

public record AuthResponse(
    string Token,
    DateTime ExpiresAt,
    UserResponse User
);
