using System.Net;
using System.Net.Http.Json;
using KaucjaGoProjektSemestralny.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using KaucjaGoProjektSemestralny.Data;
using KaucjaGoProjektSemestralny.Enums;
using KaucjaGoProjektSemestralny.Dtos.Orders;
using KaucjaGoProjektSemestralny.Entities;
using Microsoft.Extensions.DependencyInjection;
using KaucjaGoProjektSemestralny.Interfaces;

namespace KaucjaGoProjektSemestralny.IntegrationTests;

public sealed class OrdersIntegrationTests : IClassFixture<PostgresFixture>
{
    private readonly PostgresFixture _postgresFixture;


    public OrdersIntegrationTests(PostgresFixture postgresFixture )
    {
        _postgresFixture = postgresFixture;
    }

    [Fact]
    public async Task Database_WhenApplicationStarts_CanConnect()
    {
        var originalSecret = Environment.GetEnvironmentVariable("Jwt__SecretKey");
        var originalIssuer = Environment.GetEnvironmentVariable("Jwt__Issuer");
        var originalAudience = Environment.GetEnvironmentVariable("Jwt__Audience");

        try
        {
            Environment.SetEnvironmentVariable("Jwt__SecretKey", "test-secret-key-with-at-least-32-bytes");
            Environment.SetEnvironmentVariable("Jwt__Issuer", "BottleGo.Tests");
            Environment.SetEnvironmentVariable("Jwt__Audience", "BottleGo.Tests");

            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString, _ => { });
            await factory.InitializeDatabaseAsync();

            using var scope = factory.Services.CreateScope();

            var dbContext = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            var canConnect = await dbContext.Database.CanConnectAsync();

            Assert.True(canConnect);
        }
        finally
        {
            Environment.SetEnvironmentVariable("Jwt__SecretKey", originalSecret);
            Environment.SetEnvironmentVariable("Jwt__Issuer", originalIssuer);
            Environment.SetEnvironmentVariable("Jwt__Audience", originalAudience);
        }
    }

    [Fact]
    public async Task CreateOrder_WhenRequestIsValid_ReturnsCreated()
    {
        var userId = Guid.NewGuid();
        var tariff = new Tariff
        {
            Id = Guid.NewGuid(),
            Name = "Integration Test Tariff",
            MonthlyFee = 20m,
            PickupFee = 15m,
            MinimumItems = 5
        };
        var user = new User
        {
            Id = userId,
            Email = "user@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.Client,
            CreatedAt = DateTime.UtcNow
        };


        Environment.SetEnvironmentVariable("Jwt__SecretKey", "test-secret-key-with-at-least-32-bytes");
        Environment.SetEnvironmentVariable("Jwt__Issuer", "BottleGo.Tests");
        Environment.SetEnvironmentVariable("Jwt__Audience", "BottleGo.Tests");
        await using var factory = new CustomWebApplicationFactory(
            _postgresFixture.ConnectionString,
            _ => { },
            role: nameof(UserRole.Client),
            userId: userId);

        await factory.InitializeDatabaseAsync();
        using var scope = factory.Services.CreateScope();


        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();
        using var debugScope = factory.Services.CreateScope();

        dbContext.Tariffs.Add(tariff);
        await dbContext.SaveChangesAsync();
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();
        var tariffExists = await dbContext.Tariffs
            .AnyAsync(t => t.Id == tariff.Id);

        Assert.True(tariffExists);

        var tariffRepository = debugScope.ServiceProvider
            .GetRequiredService<ITariffRepository>();

        var tariffFromRepository = await tariffRepository.GetByIdAsync(tariff.Id);

        Assert.NotNull(tariffFromRepository);

        Assert.True(tariffExists);
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/Orders",
            new
            {
                tariffId = tariff.Id,
                street = "Marszałkowska 10",
                city = "Warszawa",
                postalCode = "00-001",
                notes = "Test order",
                items = new[]
                {
                    new
                    {
                        packagingType = PackagingType.PlasticBottle,
                        quantity = 5
                    }
                }
            });
        var responseBody = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.Created,
            $"Expected Created, got {(int)response.StatusCode} ({response.StatusCode}).\n" +
            $"Response body: {responseBody}"
        );
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var createdOrder = await response.Content
            .ReadFromJsonAsync<OrderResponse>();

        Assert.NotNull(createdOrder);

        var savedOrder = await dbContext.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == createdOrder.Id);
        Assert.NotEqual(Guid.Empty, createdOrder.Id);
        Assert.Equal(tariff.Id, createdOrder.TariffId);
        Assert.Equal("Marszałkowska 10", createdOrder.Street);
        Assert.Equal("Warszawa", createdOrder.City);
        Assert.Equal(OrderStatus.Created, createdOrder.Status);
        Assert.NotNull(savedOrder);
        Assert.Equal(5, savedOrder.OrderItems.First().Quantity);
        Assert.Equal(savedOrder.TariffId, createdOrder.TariffId);
        Assert.Equal(15m, savedOrder.TariffFee);
    }

    [Fact]
    public async Task CreateOrder_WhenRequestIsInvalid_ReturnsBadRequest()
    {
         var userId = Guid.NewGuid();
        var tariff = new Tariff
        {
            Id = Guid.Empty,
            Name = "Integration Test Tariff",
            MonthlyFee = 20m,
            PickupFee = 15m,
            MinimumItems = 5
        };
        var user = new User
        {
            Id = userId,
            Email = "user@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.Client,
            CreatedAt = DateTime.UtcNow
        };


        Environment.SetEnvironmentVariable("Jwt__SecretKey", "test-secret-key-with-at-least-32-bytes");
        Environment.SetEnvironmentVariable("Jwt__Issuer", "BottleGo.Tests");
        Environment.SetEnvironmentVariable("Jwt__Audience", "BottleGo.Tests");
        await using var factory = new CustomWebApplicationFactory(
            _postgresFixture.ConnectionString,
            _ => { },
            role: nameof(UserRole.Client),
            userId: userId);

        await factory.InitializeDatabaseAsync();
        using var scope = factory.Services.CreateScope();


        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        dbContext.Tariffs.Add(tariff);
        await dbContext.SaveChangesAsync();
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/Orders",
            new
            {
                tariffId = tariff.Id,
                postalCode = "00-001",
                notes = "Test order",
                items = new[]
                {
                    new
                    {
                        packagingType = PackagingType.PlasticBottle,
                        quantity = 5
                    }
                }
            });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
