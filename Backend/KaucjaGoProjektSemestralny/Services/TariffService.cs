using KaucjaGoProjektSemestralny.Dtos.Orders;
using KaucjaGoProjektSemestralny.Interfaces;
using KaucjaGoProjektSemestralny.Entities;
using KaucjaGoProjektSemestralny.Dtos.Tariffs;
using KaucjaGoProjektSemestralny.Exceptions;

namespace KaucjaGoProjektSemestralny.Services;

public class TariffService : ITariffService
{
    private readonly ITariffRepository _tariffRepository;

    public TariffService(ITariffRepository tariffRepository) =>
        _tariffRepository = tariffRepository;

    public async Task<TariffResponse> CreateAsync(CreateTariffRequest request)
    {
        var tariff = new Tariff
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            MonthlyFee = request.MonthlyFee,
            PickupFee = request.PickupFee,
            MinimumItems = request.MinimumItems
        };
        await _tariffRepository.AddAsync(tariff);
        await _tariffRepository.SaveChangesAsync();
        return MapToDto(tariff);
    }

    public async Task<TariffResponse?> GetByIdAsync(Guid id)
    {
        var tariff = await _tariffRepository.GetByIdAsync(id);
        return tariff is null ? null : MapToDto(tariff);
    }

    public async Task<List<TariffResponse>> GetAllTariffsAsync()
    {
        var tariffs = await _tariffRepository.GetAllAsync();
        return tariffs.Select(MapToDto).ToList();
    }

    private static TariffResponse MapToDto(Tariff tariff)
    {
        return new TariffResponse(
            tariff.Id,
            tariff.Name,
            tariff.MonthlyFee,
            tariff.PickupFee,
            tariff.MinimumItems);
    }
}
