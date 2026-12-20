using KaucjaGoProjektSemestralny.Interfaces;
using KaucjaGoProjektSemestralny.Entities;
using KaucjaGoProjektSemestralny.Common.Utilities;
using KaucjaGoProjektSemestralny.Dtos.Tariffs;
using KaucjaGoProjektSemestralny.Common.Results;

namespace KaucjaGoProjektSemestralny.Services;

public class TariffService : ITariffService
{
    private readonly ITariffRepository _tariffRepository;

    public TariffService(ITariffRepository tariffRepository) =>
        _tariffRepository = tariffRepository;

    public async Task<Result<TariffResponse>> CreateAsync(
        CreateTariffRequest request)
    {
        string code = request.Code.Trim().ToUpperInvariant();
        var tariff = new Tariff
        {
            Id = Guid.NewGuid(),
            Code = code,
            Name = request.Name,
            MonthlyFee = MoneyConverter.ToMajor(request.MonthlyFeeMinor),
            PickupFee = MoneyConverter.ToMajor(request.PickupFeeMinor),
            MinimumItems = request.MinimumItems
        };

        await _tariffRepository.AddAsync(tariff);
        await _tariffRepository.SaveChangesAsync();

        return Result<TariffResponse>.Success(MapToDto(tariff));
    }

    public async Task<Result<TariffResponse>> GetByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
            return Result<TariffResponse>.Failure(
                ResultStatus.InvalidRequest,
                "Invalid id",
                "TARIFF_INVALID_ID");        var tariff = await _tariffRepository.GetByIdAsync(id);
        if (tariff == null)
            return Result<TariffResponse>.Failure(
                ResultStatus.NotFound,
                "Tariff not found",
                "TARIFF_NOT_FOUND");        return Result<TariffResponse>.Success(MapToDto(tariff));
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
            tariff.Code,
            tariff.Name,
            MoneyConverter.ToMinor(tariff.MonthlyFee),
            MoneyConverter.ToMinor(tariff.PickupFee),
            tariff.MinimumItems
        );
    }
}
