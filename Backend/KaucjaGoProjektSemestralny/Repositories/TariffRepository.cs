using KaucjaGoProjektSemestralny.Interfaces;
using KaucjaGoProjektSemestralny.Data;
using KaucjaGoProjektSemestralny.Entities;
using Microsoft.EntityFrameworkCore;


namespace KaucjaGoProjektSemestralny.Repositories;

public class TariffRepository : ITariffRepository
{
    private readonly AppDbContext _dbContext;

    public TariffRepository(AppDbContext dbContext) =>
        _dbContext = dbContext;

    public async Task AddAsync(Tariff tariff) =>
        await _dbContext.Tariffs.AddAsync(tariff);

    public async Task SaveChangesAsync() =>
        await _dbContext.SaveChangesAsync();

    public async Task<Tariff?> GetByIdAsync(Guid id) =>
        await _dbContext.Tariffs
            .FirstOrDefaultAsync(t => t.Id == id);

    public async Task<List<Tariff>> GetAllAsync() =>
        await _dbContext.Tariffs
            .AsNoTracking()
            .ToListAsync();
}
