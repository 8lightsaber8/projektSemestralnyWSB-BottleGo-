using System.ComponentModel.DataAnnotations;
using KaucjaGoProjektSemestralny.Enums;

namespace KaucjaGoProjektSemestralny.Dtos.Auth;

public record RegisterRequest(
    [Required, StringLength(254, MinimumLength = 3), EmailAddress]
    string Email,

    [Required, StringLength(32, MinimumLength = 8)]
    string Password,

    [Required, StringLength(30, MinimumLength = 1)]
    string FirstName,

    [Required, StringLength(30, MinimumLength = 1)]
    string LastName,

    [Phone]
    string? PhoneNumber,

    [Required]
    UserRole? Role
);
