using KaucjaGoProjektSemestralny.Dtos;
using KaucjaGoProjektSemestralny.Entities;

namespace KaucjaGoProjektSemestralny.Interfaces;

public interface IOrderRepository
{
    Task AddAsync(Order order);
    Task<List<Order>> GetAllAsync();
    Task SaveChangesAsync();
    Task<Order?> GetByIdAsync(Guid id);
    Task<List<Order>> GetAvailableAsync();
    Task<List<Order>> GetByClientIdAsync(Guid clientId);
    Task<List<Order>> GetByCourierIdAsync(Guid courierId);
}
