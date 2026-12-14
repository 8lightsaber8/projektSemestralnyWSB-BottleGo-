using KaucjaGoProjektSemestralny.Dtos.Tariffs;
using KaucjaGoProjektSemestralny.Common.Results;
namespace KaucjaGoProjektSemestralny.Interfaces;

public interface ITariffService
{
    Task<Result<TariffResponse>> CreateAsync(CreateTariffRequest request);
    Task<Result<TariffResponse>> GetByIdAsync(Guid id);
    Task<List<TariffResponse>> GetAllTariffsAsync();
}
