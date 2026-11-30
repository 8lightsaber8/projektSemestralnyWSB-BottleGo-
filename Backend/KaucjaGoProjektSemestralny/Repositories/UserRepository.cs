using KaucjaGoProjektSemestralny.Data;
using KaucjaGoProjektSemestralny.Entities;
using KaucjaGoProjektSemestralny.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace KaucjaGoProjektSemestralny.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _dbContext;

    public UserRepository(AppDbContext dbContext) =>
        _dbContext = dbContext;

    public async Task<User?> GetByIdAsync(Guid id) =>
        await _dbContext.Users
            .Include(c => c.CourierOrders)
            .FirstOrDefaultAsync(o => o.Id == id);
    public async Task SaveChangesAsync() =>
        await _dbContext.SaveChangesAsync();

}
