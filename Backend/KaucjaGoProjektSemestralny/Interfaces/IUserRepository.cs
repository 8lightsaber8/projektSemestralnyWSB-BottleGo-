using KaucjaGoProjektSemestralny.Entities;
namespace KaucjaGoProjektSemestralny.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id);
    Task SaveChangesAsync();
}
