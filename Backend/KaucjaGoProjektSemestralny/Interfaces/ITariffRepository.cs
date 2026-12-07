using KaucjaGoProjektSemestralny.Entities;
namespace KaucjaGoProjektSemestralny.Interfaces;

public interface ITariffRepository
{
    Task<Tariff?> GetByIdAsync(Guid id);
    Task SaveChangesAsync();
    Task<List<Tariff>> GetAllAsync();
    Task AddAsync(Tariff tariff);
}
