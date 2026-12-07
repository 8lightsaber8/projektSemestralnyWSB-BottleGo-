using KaucjaGoProjektSemestralny.Dtos.Tariffs;
namespace KaucjaGoProjektSemestralny.Interfaces;

public interface ITariffService
{
    Task<TariffResponse> CreateAsync(CreateTariffRequest request);
    Task<TariffResponse?> GetByIdAsync(Guid id);
    Task<List<TariffResponse>> GetAllTariffsAsync();
}
