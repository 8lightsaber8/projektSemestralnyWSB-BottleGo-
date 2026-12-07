using KaucjaGoProjektSemestralny.Entities;
namespace KaucjaGoProjektSemestralny.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id);
    Task<User?> GetByEmailAsync(string email);
    Task SaveChangesAsync();
    Task AddAsync(User user);
}
