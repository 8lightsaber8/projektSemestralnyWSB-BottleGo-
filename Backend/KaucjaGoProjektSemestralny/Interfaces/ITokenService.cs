using KaucjaGoProjektSemestralny.Enums;
namespace KaucjaGoProjektSemestralny.Interfaces;
public interface ITokenService
{
    (string Token, DateTime ExpiresAt) GenerateToken(
        Guid userId,
        string email,
        UserRole role
    );
}
