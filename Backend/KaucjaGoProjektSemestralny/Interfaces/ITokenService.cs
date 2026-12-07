using KaucjaGoProjektSemestralny.Enums;
namespace KaucjaGoProjektSemestralny.Interfaces;

public interface ITokenService
{
    string GenerateToken(Guid userId, string email, UserRole role);
}
