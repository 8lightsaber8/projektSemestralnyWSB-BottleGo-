using System.ComponentModel.DataAnnotations;
namespace KaucjaGoProjektSemestralny.Dtos.Auth;

public record LoginRequest(
    [Required,EmailAddress]
    string Email,
    [Required]
    string Password);
