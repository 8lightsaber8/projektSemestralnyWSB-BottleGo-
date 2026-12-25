using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using KaucjaGoProjektSemestralny.Data;
using KaucjaGoProjektSemestralny.Dtos.Tariffs;
using KaucjaGoProjektSemestralny.Enums;
using KaucjaGoProjektSemestralny.Common.Results;
using KaucjaGoProjektSemestralny.Entities;
using KaucjaGoProjektSemestralny.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace KaucjaGoProjektSemestralny.IntegrationTests;

public class TariffIntegrationTests : IClassFixture<PostgresFixture>
{
    private readonly PostgresFixture _postgresFixture;

    public TariffIntegrationTests(PostgresFixture postgresFixture)
    {
        _postgresFixture = postgresFixture;
    }

    private static async Task AssertProblemCodeAsync(
        HttpResponseMessage response,
        HttpStatusCode expectedStatus,
        string expectedCode)
    {
        Assert.Equal(expectedStatus, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(
            expectedCode,
            problem.GetProperty("code").GetString());
    }

    private async Task<CustomWebApplicationFactory> CreateFactoryAsync(
        string role = nameof(UserRole.Admin),
        bool isAuthenticated = true,
        Guid? userId = null)
    {
        var factory = new CustomWebApplicationFactory(
            _postgresFixture.ConnectionString,
            _ => { },
            role,
            isAuthenticated,
            userId);

        await factory.InitializeDatabaseAsync();

        return factory;
    }

    [Fact]
    public async Task CreateTariff_AsAdmin_ReturnsCreated()
    {
        // Arrange
        var code = $"BASIC-{Guid.NewGuid():N}";
        var normalizedCode = code.Trim().ToUpperInvariant();

        var tariff = new CreateTariffRequest(
            code,
            "basic",
            30,
            10,
            1);

        await using var factory = await CreateFactoryAsync();
        using var httpClient = factory.CreateClient();

        // Act
        var response = await httpClient.PostAsJsonAsync(
            "api/tariffs",
            tariff);

        // Assert - HTTP response
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var createdTariff = await response.Content.ReadFromJsonAsync<TariffResponse>();

        Assert.NotNull(createdTariff);
        Assert.NotEqual(Guid.Empty, createdTariff.Id);
        Assert.Equal(normalizedCode, createdTariff.Code);
        Assert.Equal("basic", createdTariff.Name);
        Assert.Equal(30, createdTariff.MonthlyFeeMinor);
        Assert.Equal(10, createdTariff.PickupFeeMinor);
        Assert.Equal(1, createdTariff.MinimumItems);

        // Assert - database
        using var scope = factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var savedTariff = await dbContext.Tariffs
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == createdTariff.Id);

        Assert.NotNull(savedTariff);
        Assert.Equal(createdTariff.Id, savedTariff.Id);
        Assert.Equal(normalizedCode, savedTariff.Code);
        Assert.Equal("basic", savedTariff.Name);
        Assert.Equal(0.30m, savedTariff.MonthlyFee);
        Assert.Equal(0.10m, savedTariff.PickupFee);
        Assert.Equal(1, savedTariff.MinimumItems);
    }

    [Fact]
    public async Task CreateTariff_Anonymous_ReturnsUnauthorized()
    {
        var code = $"BASIC-{Guid.NewGuid():N}";
        var tariff = new CreateTariffRequest(code, "basic", 30, 10, 1);
        await using var factory = await CreateFactoryAsync(
            isAuthenticated: false);
        using var httpClient = factory.CreateClient();
        var response = await httpClient.PostAsJsonAsync("api/tariffs", tariff);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateTariff_Client_ReturnsForbidden()
    {
        var code = $"BASIC-{Guid.NewGuid():N}";
        var tariff = new CreateTariffRequest(code, "basic", 30, 10, 1);
        await using var factory = await CreateFactoryAsync(
            role: nameof(UserRole.Client));
        using var httpClient = factory.CreateClient();
        var response = await httpClient.PostAsJsonAsync("api/tariffs", tariff);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CreateTariff_InvalidValueInRequest_ReturnsBadRequest()
    {
        var code = $"BASIC-{Guid.NewGuid():N}";
        var tariff = new CreateTariffRequest(code, "basic", -1, 10, 1);
        await using var factory = await CreateFactoryAsync();
        using var httpClient = factory.CreateClient();
        var response = await httpClient.PostAsJsonAsync("api/tariffs", tariff);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetAllTariffs_Anonymous_ReturnsOk()
    {
        await using var factory = await CreateFactoryAsync(isAuthenticated: false);
        using var httpClient = factory.CreateClient();
        var response = await httpClient.GetAsync("api/tariffs");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var tariffs = await response.Content.ReadFromJsonAsync<List<TariffResponse>>();
        Assert.NotNull(tariffs);
    }

    [Fact]
    public async Task GetTariff_Anonymous_ReturnsOk()
    {
        var code = $"BASIC-{Guid.NewGuid():N}";

        var tariffId = Guid.NewGuid();
        await using var factory = await CreateFactoryAsync(isAuthenticated: false);
        var tariff = new Tariff
        {
            Id = tariffId,
            Code = code,
            Name = "BASIC",
            MonthlyFee = 0.30m,
            PickupFee = 0.10m,
            MinimumItems = 1,
        };
        using var scope = factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();
        dbContext.Tariffs.Add(tariff);
        await dbContext.SaveChangesAsync();
        using var httpClient = factory.CreateClient();
        var response = await httpClient.GetAsync($"api/tariffs/{tariff.Id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var responseTariff = await response.Content.ReadFromJsonAsync<TariffResponse>();
        Assert.NotNull(responseTariff);
        Assert.Equal("BASIC", responseTariff.Name);
        Assert.Equal(tariffId, responseTariff.Id);
    }

    [Fact]
    public async Task GetTariff_NotFound_ReturnsNotFound()
    {
        await using var factory = await CreateFactoryAsync(isAuthenticated: false);
        var tariffId = Guid.NewGuid();
        using var httpClient = factory.CreateClient();
        var response = await httpClient.GetAsync($"api/tariffs/{tariffId}");
        await AssertProblemCodeAsync(
            response,
            HttpStatusCode.NotFound,
            "TARIFF_NOT_FOUND");
    }
}
