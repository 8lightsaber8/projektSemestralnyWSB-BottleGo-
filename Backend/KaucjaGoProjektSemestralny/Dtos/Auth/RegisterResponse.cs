using KaucjaGoProjektSemestralny.Enums;

namespace KaucjaGoProjektSemestralny.Dtos.Auth;

public record RegisterResponse(Guid Id, string Email, string FirstName, string LastName, string? PhoneNumber, UserRole Role);
