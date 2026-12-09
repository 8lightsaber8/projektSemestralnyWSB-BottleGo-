using KaucjaGoProjektSemestralny.Data;
using KaucjaGoProjektSemestralny.Entities;
using KaucjaGoProjektSemestralny.Enums;
using KaucjaGoProjektSemestralny.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace KaucjaGoProjektSemestralny.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _dbContext;

    public OrderRepository(AppDbContext dbContext) =>
        _dbContext = dbContext;

    public async Task AddAsync(Order order) =>
        await _dbContext.Orders.AddAsync(order);

    public async Task SaveChangesAsync() =>
        await _dbContext.SaveChangesAsync();

    public async Task<Order?> GetByIdAsync(Guid id) =>
        await _dbContext.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task<List<Order>> GetAllAsync() =>
        await _dbContext.Orders
            .AsNoTracking()
            .Include(o => o.OrderItems)
            .ToListAsync();

    public async Task<List<Order>> GetAvailableAsync() =>
        await _dbContext.Orders
            .Include(o => o.OrderItems)
            .Where(o => o.Status == OrderStatus.Created)
            .ToListAsync();
    public async Task<List<Order>> GetByClientIdAsync(Guid clientId) =>
        await _dbContext.Orders
            .AsNoTracking()
            .Include(o => o.OrderItems)
            .Where(o => o.ClientId == clientId)
            .ToListAsync();
    public async Task<List<Order>> GetByCourierIdAsync(Guid courierId) =>
        await _dbContext.Orders
            .AsNoTracking()
            .Include(o => o.OrderItems)
            .Where(o => o.CourierId == courierId)
            .ToListAsync();
}
