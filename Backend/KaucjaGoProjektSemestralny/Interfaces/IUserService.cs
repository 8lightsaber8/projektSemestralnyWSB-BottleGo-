using KaucjaGoProjektSemestralny.Dtos;
namespace KaucjaGoProjektSemestralny.Interfaces;

public interface IUserService
{
    Task<UserResponse?> GetByIdAsync(Guid id);
}
