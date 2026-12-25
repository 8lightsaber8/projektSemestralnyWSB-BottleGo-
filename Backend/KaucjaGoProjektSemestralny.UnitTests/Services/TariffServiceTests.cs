using KaucjaGoProjektSemestralny.Common.Results;
using KaucjaGoProjektSemestralny.Dtos.Tariffs;
using KaucjaGoProjektSemestralny.Interfaces;
using KaucjaGoProjektSemestralny.Entities;
using KaucjaGoProjektSemestralny.Services;
using Moq;

namespace KaucjaGoProjektSemestralny.UnitTests.Services;

public class TariffServiceTests
{
    private readonly Mock<ITariffRepository> _repositoryMock;
    private readonly TariffService _tariffService;

    public TariffServiceTests()
    {
        _repositoryMock = new Mock<ITariffRepository>();
        _tariffService = new TariffService(_repositoryMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_WhenTariffDoesNotExist_ReturnsNotFound()
    {
        _repositoryMock.Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Tariff?)null);

        var result = await _tariffService.GetByIdAsync(Guid.NewGuid());

        Assert.False(result.IsSuccess);
        Assert.Equal(ResultStatus.NotFound, result.Status);
        Assert.Equal("TARIFF_NOT_FOUND", result.Code);

        _repositoryMock.Verify(
            x => x.GetByIdAsync(It.IsAny<Guid>()),
            Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_Ok_ReturnsAllTariffs()
    {
        var tariffs = new List<Tariff>
        {
            new Tariff
            {
                Id = Guid.NewGuid(),
                Code = "BASIC",
                Name = "testName1",
                MonthlyFee = 2.0m,
                PickupFee = 3.0m,
                MinimumItems = 20
            },
            new Tariff
            {
                Id = Guid.NewGuid(),
                Code = "PREMIUM",
                Name = "testName2",
                MonthlyFee = 3.0m,
                PickupFee = 3.0m,
                MinimumItems = 10
            }
        };

        _repositoryMock.Setup(x => x.GetAllAsync())
            .ReturnsAsync(tariffs);

        var result = await _tariffService.GetAllTariffsAsync();

        Assert.Equal(2, result.Count);

        Assert.Equal("BASIC", result[0].Code);
        Assert.Equal("testName1", result[0].Name);
        Assert.Equal(200, result[0].MonthlyFeeMinor);
        Assert.Equal(300, result[0].PickupFeeMinor);
        Assert.Equal(20, result[0].MinimumItems);

        Assert.Equal("PREMIUM", result[1].Code);
        Assert.Equal("testName2", result[1].Name);
        Assert.Equal(300, result[1].MonthlyFeeMinor);
        Assert.Equal(300, result[1].PickupFeeMinor);
        Assert.Equal(10, result[1].MinimumItems);

        _repositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_WhenNoTariffsExist_ReturnsEmptyList()
    {
        _repositoryMock.Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<Tariff>());

        var result = await _tariffService.GetAllTariffsAsync();

        Assert.Empty(result);

        _repositoryMock.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_Ok_ReturnsTariff()
    {
        var tariff = new Tariff
        {
            Id = Guid.NewGuid(),
            Code = "BASIC",
            Name = "testName1",
            MonthlyFee = 2.0m,
            PickupFee = 3.0m,
            MinimumItems = 10
        };

        _repositoryMock.Setup(x => x.GetByIdAsync(tariff.Id))
            .ReturnsAsync(tariff);

        var result = await _tariffService.GetByIdAsync(tariff.Id);

        Assert.Equal(ResultStatus.Success, result.Status);
        Assert.NotNull(result.Value);

        Assert.Equal("BASIC", result.Value.Code);
        Assert.Equal("testName1", result.Value.Name);
        Assert.Equal(200, result.Value.MonthlyFeeMinor);
        Assert.Equal(300, result.Value.PickupFeeMinor);
        Assert.Equal(10, result.Value.MinimumItems);

        _repositoryMock.Verify(
            x => x.GetByIdAsync(tariff.Id),
            Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_GuidEmpty_ReturnsInvalidRequestStatus()
    {
        var result = await _tariffService.GetByIdAsync(Guid.Empty);

        Assert.Equal(ResultStatus.InvalidRequest, result.Status);
        Assert.Equal("TARIFF_INVALID_ID", result.Code);

        _repositoryMock.Verify(
            x => x.GetByIdAsync(It.IsAny<Guid>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_Ok_ReturnsCreatedTariff()
    {
        var request = new CreateTariffRequest(
            "basic",
            "testName1",
            200,
            300,
            20);

        var result = await _tariffService.CreateAsync(request);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);

        Assert.NotEqual(Guid.Empty, result.Value.Id);
        Assert.Equal("BASIC", result.Value.Code);
        Assert.Equal("testName1", result.Value.Name);
        Assert.Equal(200, result.Value.MonthlyFeeMinor);
        Assert.Equal(300, result.Value.PickupFeeMinor);
        Assert.Equal(20, result.Value.MinimumItems);

        _repositoryMock.Verify(
            x => x.AddAsync(It.Is<Tariff>(t =>
                t.Code == "BASIC" &&
                t.Name == "testName1" &&
                t.MonthlyFee == 2.0m &&
                t.PickupFee == 3.0m &&
                t.MinimumItems == 20)),
            Times.Once);

        _repositoryMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }
}
