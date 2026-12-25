using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using KaucjaGoProjektSemestralny.Common.Results;
using KaucjaGoProjektSemestralny.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using KaucjaGoProjektSemestralny.Data;
using KaucjaGoProjektSemestralny.Dtos.Orders;
using KaucjaGoProjektSemestralny.Enums;
using KaucjaGoProjektSemestralny.Entities;
using Microsoft.Extensions.DependencyInjection;
using KaucjaGoProjektSemestralny.Common.Results;
using KaucjaGoProjektSemestralny.Configuration;
using KaucjaGoProjektSemestralny.Interfaces;
using Microsoft.Extensions.Options;

namespace KaucjaGoProjektSemestralny.IntegrationTests;

public sealed class OrdersIntegrationTests : IClassFixture<PostgresFixture>
{
    private readonly PostgresFixture _postgresFixture;


    public OrdersIntegrationTests(PostgresFixture postgresFixture)
    {
        _postgresFixture = postgresFixture;
    }

    private static Order CreateTestOrder(Guid clientId, Guid tariffId)
    {
        return new Order
        {
            Id = Guid.NewGuid(),
            ClientId = clientId,
            TariffId = tariffId,
            Street = "Test Street",
            City = "Warsaw",
            PostalCode = "00-001",
            Status = OrderStatus.Created
        };
    }

    private async Task<(
        CustomWebApplicationFactory Factory,
        HttpClient Client,
        Order Order,
        Guid CourierId,
        Guid ClientId
        )> CreatePickupTestContextAsync(
        UserRole authRole = UserRole.Courier,
        OrderStatus orderStatus = OrderStatus.Assigned,
        bool createAuthenticatedUser = true,
        Guid? tokenUserId = null,
        Guid? assignedCourierId = null)
    {
        var uniqueSuffix = Guid.NewGuid().ToString("N");

        var clientId = Guid.NewGuid();
        var courierId = authRole == UserRole.Courier
            ? Guid.NewGuid()
            : clientId;

        var tariff = new Tariff
        {
            Id = Guid.NewGuid(),
            Name = "Integration Test Tariff",
            MonthlyFee = 20m,
            PickupFee = 15m,
            MinimumItems = 5,
            Code = $"TEST-{uniqueSuffix}"
        };

        var clientUser = new User
        {
            Id = clientId,
            Email = $"client-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "Client",
            Role = UserRole.Client,
            CreatedAt = DateTime.UtcNow
        };

        var courierUser = new User
        {
            Id = courierId,
            Email = $"courier-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "Courier",
            Role = UserRole.Courier,
            CreatedAt = DateTime.UtcNow
        };

        var order = CreateTestOrder(clientId, tariff.Id);
        order.Status = orderStatus;

        if (orderStatus == OrderStatus.Assigned && assignedCourierId.HasValue)
        {
            order.CourierId = assignedCourierId.Value;
            order.AssignedAt = DateTime.UtcNow;
        }
        else if (orderStatus == OrderStatus.Assigned
                 && authRole == UserRole.Courier
                 && createAuthenticatedUser)
        {
            order.CourierId = courierId;
            order.AssignedAt = DateTime.UtcNow;
        }

        var authenticatedUserId = authRole == UserRole.Courier
            ? courierId
            : clientId;

        var factory = new CustomWebApplicationFactory(
            _postgresFixture.ConnectionString,
            _ => { },
            role: authRole.ToString(),
            userId: tokenUserId ?? authenticatedUserId);

        await factory.InitializeDatabaseAsync();

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            dbContext.Users.Add(clientUser);
            dbContext.Tariffs.Add(tariff);

            if (createAuthenticatedUser && authRole == UserRole.Courier)
                dbContext.Users.Add(courierUser);

            if (assignedCourierId.HasValue && assignedCourierId.Value != courierId)
            {
                dbContext.Users.Add(new User
                {
                    Id = assignedCourierId.Value,
                    Email = $"assigned-{uniqueSuffix}@test.com",
                    PasswordHash = "test-password-hash",
                    FirstName = "Assigned",
                    LastName = "Courier",
                    Role = UserRole.Courier,
                    CreatedAt = DateTime.UtcNow
                });
            }

            dbContext.Orders.Add(order);
            await dbContext.SaveChangesAsync();
        }

        return (factory, factory.CreateClient(), order, courierId, clientId);
    }

    private static async Task AssertProblemCodeAsync(
        HttpResponseMessage response,
        HttpStatusCode expectedStatus,
        string expectedCode)
    {
        Assert.Equal(expectedStatus, response.StatusCode);

        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        var code = document.RootElement
            .GetProperty("code")
            .GetString();

        Assert.Equal(expectedCode, code);
    }

    [Fact]
    public async Task Database_WhenApplicationStarts_CanConnect()
    {
        await using var factory = new CustomWebApplicationFactory(
            _postgresFixture.ConnectionString, _ => { });
        await factory.InitializeDatabaseAsync();

        using var scope = factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();
        var jwtOptions = factory.Services
            .GetRequiredService<IOptions<JwtOptions>>()
            .Value;

        Assert.True(
            System.Text.Encoding.UTF8.GetByteCount(jwtOptions.SecretKey) >= 32,
            $"JWT SecretKey length: {System.Text.Encoding.UTF8.GetByteCount(jwtOptions.SecretKey)}");
        var canConnect = await dbContext.Database.CanConnectAsync();

        Assert.True(canConnect);
    }

    [Fact]
    public async Task CreateOrder_WhenRequestIsValid_ReturnsCreated()
    {
        var userId = Guid.NewGuid();
        var uniqueSuffix = Guid.NewGuid().ToString("N");

        var tariff = new Tariff
        {
            Id = Guid.NewGuid(),
            Name = "Integration Test Tariff",
            MonthlyFee = 20m,
            PickupFee = 15m,
            MinimumItems = 5,
            Code = $"TEST-{uniqueSuffix}"
        };
        var user = new User
        {
            Id = userId,
            Email = $"user-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.Client,
            CreatedAt = DateTime.UtcNow
        };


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
        var tariffExists = await dbContext.Tariffs
            .AnyAsync(t => t.Id == tariff.Id);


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

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };


        var createdOrder = JsonSerializer.Deserialize<OrderResponse>(
            responseBody,
            jsonOptions
        );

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
    public async Task CreateOrder_WhenAddressIsMissing_ReturnsBadRequest()
    {
        var userId = Guid.NewGuid();
        var uniqueSuffix = Guid.NewGuid().ToString("N");

        var tariff = new Tariff
        {
            Id = Guid.NewGuid(),
            Name = "Integration Test Tariff",
            MonthlyFee = 20m,
            PickupFee = 15m,
            MinimumItems = 5,
            Code = $"TEST-{uniqueSuffix}"
        };
        var user = new User
        {
            Id = userId,
            Email = $"user-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.Client,
            CreatedAt = DateTime.UtcNow
        };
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
        var ordersCount = await dbContext.Orders
            .CountAsync(o => o.ClientId == userId);

        Assert.Equal(0, ordersCount);
    }

    [Fact]
    public async Task GetAllOrdersAsync_ValidRequest_ReturnsOk()
    {
        var userId = Guid.NewGuid();
        var uniqueSuffix = Guid.NewGuid().ToString("N");
        var tariff = new Tariff
        {
            Id = Guid.NewGuid(),
            Name = "Integration Test Tariff",
            MonthlyFee = 20m,
            PickupFee = 15m,
            MinimumItems = 5,
            Code = $"TEST-{uniqueSuffix}"
        };

        var orders = new List<Order>
        {
            new Order
            {
                Id = Guid.NewGuid(),
                ClientId = userId,
                TariffId = tariff.Id,
                Street = "Test Street 1",
                City = "Warsaw",
                PostalCode = "00-001"
            },
            new Order
            {
                Id = Guid.NewGuid(),
                ClientId = userId,
                TariffId = tariff.Id,
                Street = "Test Street 2",
                City = "Warsaw",
                PostalCode = "00-002"
            }
        };
        var user = new User
        {
            Id = userId,
            Email = $"user-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.Client,
            CreatedAt = DateTime.UtcNow
        };
        await using var factory = new CustomWebApplicationFactory(
            _postgresFixture.ConnectionString,
            _ => { },
            role: nameof(UserRole.Admin),
            userId: userId);
        await factory.InitializeDatabaseAsync();
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();
        dbContext.Users.Add(user);
        dbContext.Tariffs.Add(tariff);

        await dbContext.SaveChangesAsync();

        dbContext.Orders.AddRange(orders);

        await dbContext.SaveChangesAsync();
        using var client = factory.CreateClient();
        var response = await client.GetAsync(
            "/api/Orders");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetOrderById_WhenOrderExists_ReturnsOk()
    {
        var userId = Guid.NewGuid();
        var uniqueSuffix = Guid.NewGuid().ToString("N");
        var tariff = new Tariff
        {
            Id = Guid.NewGuid(),
            Name = "Integration Test Tariff",
            MonthlyFee = 20m,
            PickupFee = 15m,
            MinimumItems = 5,
            Code = $"TEST-{uniqueSuffix}"
        };
        var user = new User
        {
            Id = userId,
            Email = $"user-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.Client,
            CreatedAt = DateTime.UtcNow
        };
        var order = CreateTestOrder(userId, tariff.Id);
        await using var factory = new CustomWebApplicationFactory(
            _postgresFixture.ConnectionString,
            _ => { },
            role: nameof(UserRole.Admin),
            userId: userId);
        await factory.InitializeDatabaseAsync();
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();
        dbContext.Tariffs.Add(tariff);
        await dbContext.SaveChangesAsync();
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();
        using var client = factory.CreateClient();
        var response = await client.GetAsync(
            $"/api/Orders/{order.Id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var responseBody = await response.Content.ReadAsStringAsync();
        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };
        var deserialize = JsonSerializer.Deserialize<OrderResponse>(
            responseBody,
            jsonOptions
        );
        Assert.NotNull(deserialize);
        Assert.Equal(order.Id, deserialize.Id);
        Assert.Equal(order.ClientId, deserialize.ClientId);
        Assert.Equal(order.TariffId, deserialize.TariffId);
        Assert.Equal(order.Street, deserialize.Street);
        Assert.Equal(order.City, deserialize.City);
        Assert.Equal(order.PostalCode, deserialize.PostalCode);
        Assert.Equal(order.Notes, deserialize.Notes);
    }

    [Fact]
    public async Task GetOrderById_WhenOrderDoesNotExist_ReturnsNotFound()
    {
        var userId = Guid.NewGuid();
        await using var factory = new CustomWebApplicationFactory(
            _postgresFixture.ConnectionString,
            _ => { },
            role: nameof(UserRole.Admin),
            userId: userId);
        await factory.InitializeDatabaseAsync();
        using var scope = factory.Services.CreateScope();
        var orderId = Guid.NewGuid();
        await factory.InitializeDatabaseAsync();
        using var client = factory.CreateClient();
        var response = await client.GetAsync(
            $"/api/Orders/{orderId}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetOrderById_WhenClientRequestsAnotherClientsOrder_ReturnsForbidden()
    {
        var userId = Guid.NewGuid();
        var tariffId = Guid.NewGuid();
        var uniqueSuffix = Guid.NewGuid().ToString("N");
        var anotherId = Guid.NewGuid();
        var firstUser = new User
        {
            Id = userId,
            Email = $"user-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.Client,
            CreatedAt = DateTime.UtcNow
        };
        var tariff = new Tariff
        {
            Id = tariffId,
            Name = "Integration Test Tariff",
            MonthlyFee = 20m,
            PickupFee = 15m,
            MinimumItems = 5,
            Code = $"TEST-{uniqueSuffix}"
        };
        var anotherUser = new User
        {
            Id = anotherId,
            Email = $"another-user-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.Client,
            CreatedAt = DateTime.UtcNow
        };
        var order = CreateTestOrder(anotherId, tariffId);
        await using var factory = new CustomWebApplicationFactory(
            _postgresFixture.ConnectionString,
            _ => { },
            role: nameof(UserRole.Client),
            userId: userId);
        await factory.InitializeDatabaseAsync();
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();
        dbContext.Users.Add(anotherUser);
        await dbContext.SaveChangesAsync();
        dbContext.Users.Add(firstUser);
        await dbContext.SaveChangesAsync();
        dbContext.Tariffs.Add(tariff);
        await dbContext.SaveChangesAsync();
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();
        using var client = factory.CreateClient();
        var response = await client.GetAsync(
            $"/api/Orders/{order.Id}"
        );
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task GetOrderById_WhenCourierRequestsUnassignedOrder_ReturnsForbidden()
    {
        var clientId = Guid.NewGuid();
        var courierId = Guid.NewGuid();
        var tariffId = Guid.NewGuid();
        var uniqueSuffix = Guid.NewGuid().ToString("N");
        var courier = new User
        {
            Id = courierId,
            Email = $"courier-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "Courier",
            Role = UserRole.Courier,
            CreatedAt = DateTime.UtcNow
        };
        var client = new User
        {
            Id = clientId,
            Email = $"user-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "Client",
            Role = UserRole.Client,
            CreatedAt = DateTime.UtcNow
        };
        var tariff = new Tariff
        {
            Id = tariffId,
            Name = "Integration Test Tariff",
            MonthlyFee = 20m,
            PickupFee = 15m,
            MinimumItems = 5,
            Code = $"TEST-{uniqueSuffix}"
        };
        var order = CreateTestOrder(clientId, tariffId);
        await using var factory = new CustomWebApplicationFactory(
            _postgresFixture.ConnectionString,
            _ => { },
            role: nameof(UserRole.Courier),
            userId: courierId);
        await factory.InitializeDatabaseAsync();
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();
        dbContext.Users.Add(courier);
        await dbContext.SaveChangesAsync();
        dbContext.Users.Add(client);
        await dbContext.SaveChangesAsync();
        dbContext.Tariffs.Add(tariff);
        await dbContext.SaveChangesAsync();
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();
        using var httpClient = factory.CreateClient();
        var response = await httpClient.GetAsync(
            $"/api/Orders/{order.Id}"
        );
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task TakeOrder_WhenOrderIsAvailable_ReturnsOk()
    {
        var userId = Guid.NewGuid();
        var uniqueSuffix = Guid.NewGuid().ToString("N");
        var tariff = new Tariff
        {
            Id = Guid.NewGuid(),
            Name = "Integration Test Tariff",
            MonthlyFee = 20m,
            PickupFee = 15m,
            MinimumItems = 5,
            Code = $"TEST-{uniqueSuffix}"
        };
        var user = new User
        {
            Id = userId,
            Email = $"user-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.Courier,
            CreatedAt = DateTime.UtcNow
        };
        var order = CreateTestOrder(userId, tariff.Id);
        await using var factory = new CustomWebApplicationFactory(
            _postgresFixture.ConnectionString,
            _ => { },
            role: nameof(UserRole.Courier),
            userId: userId);
        await factory.InitializeDatabaseAsync();
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();
        dbContext.Tariffs.Add(tariff);
        await dbContext.SaveChangesAsync();
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();
        using var client = factory.CreateClient();
        var response = await client.PostAsync(
            $"/api/Orders/{order.Id}/take",
            null
        );
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var responseBody = await response.Content.ReadAsStringAsync();
        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };
        var takenOrder = JsonSerializer.Deserialize<OrderResponse>(
            responseBody,
            jsonOptions
        );

        Assert.NotNull(takenOrder);
        Assert.Equal(OrderStatus.Assigned, takenOrder.Status);
        Assert.NotNull(takenOrder.AssignedAt);
    }

    [Fact]
    public async Task TakeOrder_WhenOrderIsAlreadyAssigned_ReturnsConflict()
    {
        var clientId = Guid.NewGuid();
        var uniqueSuffix = Guid.NewGuid().ToString("N");
        var firstCourierId = Guid.NewGuid();
        var secondCourierId = Guid.NewGuid();
        var tariffId = Guid.NewGuid();
        var client = new User
        {
            Id = clientId,
            Email = $"client-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "Client",
            Role = UserRole.Client,
            CreatedAt = DateTime.UtcNow
        };
        var firstCourier = new User
        {
            Id = firstCourierId,
            Email = $"first-courier-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "Courier",
            Role = UserRole.Courier,
            CreatedAt = DateTime.UtcNow
        };
        var secondCourier = new User
        {
            Id = secondCourierId,
            Email = $"second-courier-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "Courier",
            Role = UserRole.Courier,
            CreatedAt = DateTime.UtcNow
        };
        var tariff = new Tariff
        {
            Id = tariffId,
            Name = "Integration Test Tariff",
            MonthlyFee = 20m,
            PickupFee = 15m,
            MinimumItems = 5,
            Code = $"TEST-{uniqueSuffix}"
        };
        var order = CreateTestOrder(clientId, tariffId);
        order.CourierId = firstCourierId;
        order.Status = OrderStatus.Assigned;
        await using var factory = new CustomWebApplicationFactory(
            _postgresFixture.ConnectionString,
            _ => { },
            role: nameof(UserRole.Courier),
            userId: secondCourierId);
        await factory.InitializeDatabaseAsync();
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();
        dbContext.Users.AddRange(client, firstCourier, secondCourier);
        await dbContext.SaveChangesAsync();
        dbContext.Tariffs.Add(tariff);
        await dbContext.SaveChangesAsync();
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();
        using var httpClient = factory.CreateClient();
        var response = await httpClient.PostAsync(
            $"/api/Orders/{order.Id}/take",
            null);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task TakeOrder_WhenOrderDoesNotExist_ReturnsNotFound()
    {
        var userId = Guid.NewGuid();
        await using var factory = new CustomWebApplicationFactory(
            _postgresFixture.ConnectionString,
            _ => { },
            role: nameof(UserRole.Courier),
            userId: userId);
        await factory.InitializeDatabaseAsync();
        var orderId = Guid.NewGuid();
        using var client = factory.CreateClient();
        var response = await client.PostAsync(
            $"/api/Orders/{orderId}/take",
            null);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task TakeOrder_WhenUserIsNotCourier_ReturnsForbidden()
    {
        var userId = Guid.NewGuid();
        var uniqueSuffix = Guid.NewGuid().ToString("N");
        var tariff = new Tariff
        {
            Id = Guid.NewGuid(),
            Name = "Integration Test Tariff",
            MonthlyFee = 20m,
            PickupFee = 15m,
            MinimumItems = 5,
            Code = $"TEST-{uniqueSuffix}"
        };
        var user = new User
        {
            Id = userId,
            Email = $"user-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.Client,
            CreatedAt = DateTime.UtcNow
        };
        var order = CreateTestOrder(userId, tariff.Id);
        await using var factory = new CustomWebApplicationFactory(
            _postgresFixture.ConnectionString,
            _ => { },
            role: nameof(UserRole.Client),
            userId: userId);
        await factory.InitializeDatabaseAsync();
        var dbContext = factory.Services.GetRequiredService<AppDbContext>();
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();
        dbContext.Tariffs.Add(tariff);
        await dbContext.SaveChangesAsync();
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();
        using var httpClient = factory.CreateClient();
        var response = await httpClient.PostAsync(
            $"/api/Orders/{order.Id}/take",
            null);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CompleteOrder_WhenRequestIsValid_ReturnsOk()
    {
        var clientId = Guid.NewGuid();
        var courierId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var tariffId = Guid.NewGuid();
        var uniqueSuffix = Guid.NewGuid().ToString("N");
        var tariff = new Tariff
        {
            Id = tariffId,
            Name = "Integration Test Tariff",
            MonthlyFee = 20m,
            PickupFee = 15m,
            MinimumItems = 5,
            Code = $"TEST-{uniqueSuffix}"
        };
        var client = new User
        {
            Id = clientId,
            Email = $"user-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.Client,
            CreatedAt = DateTime.UtcNow
        };
        var courier = new User
        {
            Id = courierId,
            Email = $"courier-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "Courier",
            Role = UserRole.Courier,
            CreatedAt = DateTime.UtcNow
        };
        var orderItems = new List<OrderItem>
        {
            new OrderItem
            {
                Id = itemId,
                Quantity = 25,
                PackagingType = PackagingType.MetalCan,
                DepositPerUnit = 0.50m
            }
        };
        var order = CreateTestOrder(clientId, tariff.Id);
        order.CourierId = courierId;
        order.Status = OrderStatus.PickedUp;
        order.OrderItems = orderItems;
        order.TariffFee = tariff.PickupFee;
        await using var factory = new CustomWebApplicationFactory(
            _postgresFixture.ConnectionString,
            _ => { },
            role: nameof(UserRole.Courier),
            userId: courierId);

        await factory.InitializeDatabaseAsync();
        var dbContext = factory.Services.GetRequiredService<AppDbContext>();
        dbContext.Users.Add(courier);
        await dbContext.SaveChangesAsync();
        dbContext.Users.Add(client);
        await dbContext.SaveChangesAsync();
        dbContext.Tariffs.Add(tariff);
        await dbContext.SaveChangesAsync();
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();

        using var httpClient = factory.CreateClient();
        var request = new CompleteOrderRequest(
            new Dictionary<Guid, CompleteOrderItemRequest>
            {
                [itemId] = new CompleteOrderItemRequest(
                    AcceptedQuantity: 20,
                    RejectedQuantity: 5
                )
            }
        );

        var response = await httpClient.PostAsJsonAsync(
            $"/api/Orders/{order.Id}/complete",
            request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var responseBody = await response.Content.ReadAsStringAsync();

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };
        var completedOrder = JsonSerializer.Deserialize<OrderResponse>(
            responseBody, jsonOptions
        );
        await using var scope = factory.Services.CreateAsyncScope();

        var updatedDbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var updatedOrder = await updatedDbContext.Orders
            .Include(o => o.LedgerEntries)
            .AsNoTracking()
            .FirstAsync(o => o.Id == order.Id);
        Assert.NotNull(completedOrder);
        Assert.Equal(OrderStatus.Completed, completedOrder.Status);
        Assert.Equal(20, completedOrder.OrderItems[0].AcceptedQuantity);
        Assert.Equal(5, completedOrder.OrderItems[0].RejectedQuantity);
        Assert.Equal(7.80m, updatedOrder.CourierEarnings);
        Assert.Equal(10.00m, updatedOrder.PickupFee);
        Assert.Equal(2.20m, updatedOrder.PlatformFee);
        Assert.Equal(5, updatedOrder.LedgerEntries.Count);
    }

    [Fact]
    public async Task CompleteOrder_WhenOrderDoesNotExist_ReturnsNotFound()
    {
        var itemId = Guid.NewGuid();
        var courierId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        await using var factory = new CustomWebApplicationFactory(
            _postgresFixture.ConnectionString,
            _ => { },
            role: nameof(UserRole.Courier),
            userId: courierId);
        await factory.InitializeDatabaseAsync();

        using var httpClient = factory.CreateClient();
        var request = new CompleteOrderRequest(
            new Dictionary<Guid, CompleteOrderItemRequest>
            {
                [itemId] = new CompleteOrderItemRequest(
                    AcceptedQuantity: 20,
                    RejectedQuantity: 5
                )
            }
        );
        var response = await httpClient.PostAsJsonAsync(
            $"/api/Orders/{orderId}/complete",
            request);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();

        Assert.Equal("ORDER_NOT_FOUND", problem!.Code);
    }

    [Fact]
    public async Task CompleteOrder_WhenOrderIsNotPickedUp_ReturnsConflict()
    {
        var itemId = Guid.NewGuid();
        var courierId = Guid.NewGuid();
        var clientId = Guid.NewGuid();
        var tariffId = Guid.NewGuid();
        var courier = new User
        {
            Id = courierId,
            Email = $"courier-{courierId}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "Courier",
            Role = UserRole.Courier,
            CreatedAt = DateTime.UtcNow
        };
        var client = new User
        {
            Id = clientId,
            Email = $"client-{courierId}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "Client",
            Role = UserRole.Client,
            CreatedAt = DateTime.UtcNow
        };
        var uniqueSuffix = Guid.NewGuid().ToString("N");

        var tariff = new Tariff
        {
            Id = tariffId,
            Name = "Integration Test Tariff",
            MonthlyFee = 20m,
            PickupFee = 15m,
            MinimumItems = 5,
            Code = $"TEST-{uniqueSuffix}"
        };
        var order = CreateTestOrder(clientId, tariffId);
        order.CourierId = courierId;
        order.Status = OrderStatus.Assigned;
        await using var factory = new CustomWebApplicationFactory(
            _postgresFixture.ConnectionString,
            _ => { },
            role: nameof(UserRole.Courier),
            userId: courierId);
        await factory.InitializeDatabaseAsync();
        var dbContext = factory.Services.GetRequiredService<AppDbContext>();
        dbContext.Tariffs.Add(tariff);
        await dbContext.SaveChangesAsync();
        dbContext.Users.Add(client);
        await dbContext.SaveChangesAsync();
        dbContext.Users.Add(courier);
        await dbContext.SaveChangesAsync();
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();
        using var httpClient = factory.CreateClient();
        var request = new CompleteOrderRequest(
            new Dictionary<Guid, CompleteOrderItemRequest>
            {
                [itemId] = new CompleteOrderItemRequest(
                    AcceptedQuantity: 20,
                    RejectedQuantity: 5
                )
            }
        );
        var response = await httpClient.PostAsJsonAsync(
            $"/api/Orders/{order.Id}/complete",
            request);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
        Assert.Equal("ORDER_NOT_READY_FOR_COMPLETION", problem!.Code);
        Assert.Equal(OrderStatus.Assigned, order.Status);
    }

    [Fact]
    public async Task CompleteOrder_WhenOrderIsAssignedToAnotherCourier_ReturnsForbidden()
    {
        var itemId = Guid.NewGuid();
        var firstCourierId = Guid.NewGuid();
        var secondCourierId = Guid.NewGuid();
        var clientId = Guid.NewGuid();
        var tariffId = Guid.NewGuid();
        var client = new User
        {
            Id = clientId,
            Email = $"client-{clientId}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "Client",
            Role = UserRole.Client,
            CreatedAt = DateTime.UtcNow
        };
        var firstCourier = new User
        {
            Id = firstCourierId,
            Email = $"courier-{firstCourierId}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "Courier",
            Role = UserRole.Courier,
            CreatedAt = DateTime.UtcNow
        };
        var secondCourier = new User
        {
            Id = secondCourierId,
            Email = $"courier-{secondCourierId}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "Courier",
            Role = UserRole.Courier,
            CreatedAt = DateTime.UtcNow
        };
        var tariff = new Tariff
        {
            Id = tariffId,
            Name = "Integration Test Tariff",
            MonthlyFee = 20m,
            PickupFee = 15m,
            MinimumItems = 5,
            Code = $"TEST-{firstCourierId}"
        };
        var orderItems = new List<OrderItem>
        {
            new OrderItem
            {
                Id = itemId,
                Quantity = 25,
                PackagingType = PackagingType.MetalCan,
                DepositPerUnit = 0.50m
            }
        };
        var order = CreateTestOrder(clientId, tariffId);
        order.CourierId = firstCourierId;
        order.Status = OrderStatus.PickedUp;
        order.TariffFee = tariff.PickupFee;
        order.OrderItems = orderItems;

        await using var factory = new CustomWebApplicationFactory(
            _postgresFixture.ConnectionString,
            _ => { },
            role: nameof(UserRole.Courier),
            userId: secondCourierId);
        await factory.InitializeDatabaseAsync();
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();
        dbContext.Users.AddRange(client, firstCourier, secondCourier);
        await dbContext.SaveChangesAsync();
        dbContext.Tariffs.Add(tariff);
        await dbContext.SaveChangesAsync();
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();
        using var httpClient = factory.CreateClient();
        var request = new CompleteOrderRequest(
            new Dictionary<Guid, CompleteOrderItemRequest>
            {
                [itemId] = new CompleteOrderItemRequest(
                    AcceptedQuantity: 20,
                    RejectedQuantity: 5
                )
            }
        );
        var response = await httpClient.PostAsJsonAsync(
            $"/api/Orders/{order.Id}/complete",
            request);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
        Assert.Equal("ORDER_ASSIGNED_TO_ANOTHER_COURIER", problem.Code);
        Assert.Equal(OrderStatus.PickedUp, order.Status);
        Assert.Equal(0, order.LedgerEntries.Count);
    }

    [Fact]
    public async Task CompleteOrder_WhenAcceptedQuantityIsNegative_ReturnsBadRequest()
    {
        var clientId = Guid.NewGuid();
        var courierId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var tariffId = Guid.NewGuid();
        var uniqueSuffix = Guid.NewGuid().ToString("N");
        var tariff = new Tariff
        {
            Id = tariffId,
            Name = "Integration Test Tariff",
            MonthlyFee = 20m,
            PickupFee = 15m,
            MinimumItems = 5,
            Code = $"TEST-{uniqueSuffix}"
        };
        var client = new User
        {
            Id = clientId,
            Email = $"user-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.Client,
            CreatedAt = DateTime.UtcNow
        };
        var courier = new User
        {
            Id = courierId,
            Email = $"courier-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "Courier",
            Role = UserRole.Courier,
            CreatedAt = DateTime.UtcNow
        };
        var orderItems = new List<OrderItem>
        {
            new OrderItem
            {
                Id = itemId,
                Quantity = 25,
                PackagingType = PackagingType.MetalCan,
                DepositPerUnit = 0.50m
            }
        };
        var order = CreateTestOrder(clientId, tariff.Id);
        order.CourierId = courierId;
        order.Status = OrderStatus.PickedUp;
        order.OrderItems = orderItems;
        order.TariffFee = tariff.PickupFee;
        await using var factory = new CustomWebApplicationFactory(
            _postgresFixture.ConnectionString,
            _ => { },
            role: nameof(UserRole.Courier),
            userId: courierId);

        await factory.InitializeDatabaseAsync();
        var dbContext = factory.Services.GetRequiredService<AppDbContext>();
        dbContext.Users.Add(courier);
        await dbContext.SaveChangesAsync();
        dbContext.Users.Add(client);
        await dbContext.SaveChangesAsync();
        dbContext.Tariffs.Add(tariff);
        await dbContext.SaveChangesAsync();
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();

        using var httpClient = factory.CreateClient();
        var request = new CompleteOrderRequest(
            new Dictionary<Guid, CompleteOrderItemRequest>
            {
                [itemId] = new CompleteOrderItemRequest(
                    AcceptedQuantity: -1,
                    RejectedQuantity: 5
                )
            }
        );
        var response = await httpClient.PostAsJsonAsync(
            $"/api/Orders/{order.Id}/complete",
            request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
        Assert.Equal("ORDER_ACCEPTED_QUANTITY_NEGATIVE", problem.Code);
        Assert.Equal(OrderStatus.PickedUp, order.Status);
        Assert.Equal(0, order.LedgerEntries.Count);
    }

    [Fact]
    public async Task CompleteOrder_WhenRejectedQuantityIsNegative_ReturnsBadRequest()
    {
        var clientId = Guid.NewGuid();
        var courierId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var tariffId = Guid.NewGuid();
        var uniqueSuffix = Guid.NewGuid().ToString("N");
        var tariff = new Tariff
        {
            Id = tariffId,
            Name = "Integration Test Tariff",
            MonthlyFee = 20m,
            PickupFee = 15m,
            MinimumItems = 5,
            Code = $"TEST-{uniqueSuffix}"
        };
        var client = new User
        {
            Id = clientId,
            Email = $"user-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.Client,
            CreatedAt = DateTime.UtcNow
        };
        var courier = new User
        {
            Id = courierId,
            Email = $"courier-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "Courier",
            Role = UserRole.Courier,
            CreatedAt = DateTime.UtcNow
        };
        var orderItems = new List<OrderItem>
        {
            new OrderItem
            {
                Id = itemId,
                Quantity = 25,
                PackagingType = PackagingType.MetalCan,
                DepositPerUnit = 0.50m
            }
        };
        var order = CreateTestOrder(clientId, tariff.Id);
        order.CourierId = courierId;
        order.Status = OrderStatus.PickedUp;
        order.OrderItems = orderItems;
        order.TariffFee = tariff.PickupFee;
        await using var factory = new CustomWebApplicationFactory(
            _postgresFixture.ConnectionString,
            _ => { },
            role: nameof(UserRole.Courier),
            userId: courierId);

        await factory.InitializeDatabaseAsync();
        var dbContext = factory.Services.GetRequiredService<AppDbContext>();
        dbContext.Users.Add(courier);
        await dbContext.SaveChangesAsync();
        dbContext.Users.Add(client);
        await dbContext.SaveChangesAsync();
        dbContext.Tariffs.Add(tariff);
        await dbContext.SaveChangesAsync();
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();

        using var httpClient = factory.CreateClient();
        var request = new CompleteOrderRequest(
            new Dictionary<Guid, CompleteOrderItemRequest>
            {
                [itemId] = new CompleteOrderItemRequest(
                    AcceptedQuantity: 5,
                    RejectedQuantity: -1
                )
            }
        );
        var response = await httpClient.PostAsJsonAsync(
            $"/api/Orders/{order.Id}/complete",
            request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
        Assert.Equal("ORDER_REJECTED_QUANTITY_NEGATIVE", problem.Code);
        Assert.Equal(OrderStatus.PickedUp, order.Status);
        Assert.Equal(0, order.LedgerEntries.Count);
    }

    [Fact]
    public async Task CompleteOrder_WhenAcceptedAndRejectedQuantitiesExceedOrderedQuantity_CompletesOrder()
    {
        var clientId = Guid.NewGuid();
        var courierId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var tariffId = Guid.NewGuid();
        var uniqueSuffix = Guid.NewGuid().ToString("N");
        var tariff = new Tariff
        {
            Id = tariffId,
            Name = "Integration Test Tariff",
            MonthlyFee = 20m,
            PickupFee = 15m,
            MinimumItems = 5,
            Code = $"TEST-{uniqueSuffix}"
        };
        var client = new User
        {
            Id = clientId,
            Email = $"user-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "User",
            Role = UserRole.Client,
            CreatedAt = DateTime.UtcNow
        };
        var courier = new User
        {
            Id = courierId,
            Email = $"courier-{uniqueSuffix}@test.com",
            PasswordHash = "test-password-hash",
            FirstName = "Test",
            LastName = "Courier",
            Role = UserRole.Courier,
            CreatedAt = DateTime.UtcNow
        };
        var orderItems = new List<OrderItem>
        {
            new OrderItem
            {
                Id = itemId,
                Quantity = 25,
                PackagingType = PackagingType.MetalCan,
                DepositPerUnit = 0.50m
            }
        };
        var order = CreateTestOrder(clientId, tariff.Id);
        order.CourierId = courierId;
        order.Status = OrderStatus.PickedUp;
        order.OrderItems = orderItems;
        order.TariffFee = tariff.PickupFee;
        await using var factory = new CustomWebApplicationFactory(
            _postgresFixture.ConnectionString,
            _ => { },
            role: nameof(UserRole.Courier),
            userId: courierId);

        await factory.InitializeDatabaseAsync();
        var dbContext = factory.Services.GetRequiredService<AppDbContext>();
        dbContext.Users.Add(courier);
        await dbContext.SaveChangesAsync();
        dbContext.Users.Add(client);
        await dbContext.SaveChangesAsync();
        dbContext.Tariffs.Add(tariff);
        await dbContext.SaveChangesAsync();
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync();

        using var httpClient = factory.CreateClient();
        var request = new CompleteOrderRequest(
            new Dictionary<Guid, CompleteOrderItemRequest>
            {
                [itemId] = new CompleteOrderItemRequest(
                    AcceptedQuantity: 20,
                    RejectedQuantity: 10
                )
            }
        );
        var response = await httpClient.PostAsJsonAsync(
            $"/api/Orders/{order.Id}/complete",
            request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        await dbContext.Entry(order).ReloadAsync();

        Assert.Equal(OrderStatus.Completed, order.Status);
    }

    [Fact]
        public async Task CompleteOrder_WhenRequestContainsUnknownItem_ReturnsBadRequest()
        {
            var clientId = Guid.NewGuid();
            var courierId = Guid.NewGuid();
            var unknownItemId = Guid.NewGuid();
            var itemId = Guid.NewGuid();
            var tariffId = Guid.NewGuid();
            var uniqueSuffix = Guid.NewGuid().ToString("N");
            var tariff = new Tariff
            {
                Id = tariffId,
                Name = "Integration Test Tariff",
                MonthlyFee = 20m,
                PickupFee = 15m,
                MinimumItems = 5,
                Code = $"TEST-{uniqueSuffix}"
            };
            var client = new User
            {
                Id = clientId,
                Email = $"user-{uniqueSuffix}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "User",
                Role = UserRole.Client,
                CreatedAt = DateTime.UtcNow
            };
            var courier = new User
            {
                Id = courierId,
                Email = $"courier-{uniqueSuffix}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "Courier",
                Role = UserRole.Courier,
                CreatedAt = DateTime.UtcNow
            };
            var orderItems = new List<OrderItem>
            {
                new OrderItem
                {
                    Id = itemId,
                    Quantity = 25,
                    PackagingType = PackagingType.MetalCan,
                    DepositPerUnit = 0.50m
                }
            };
            var order = CreateTestOrder(clientId, tariff.Id);
            order.CourierId = courierId;
            order.Status = OrderStatus.PickedUp;
            order.OrderItems = orderItems;
            order.TariffFee = tariff.PickupFee;
            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Courier),
                userId: courierId);

            await factory.InitializeDatabaseAsync();
            var dbContext = factory.Services.GetRequiredService<AppDbContext>();
            dbContext.Users.Add(courier);
            await dbContext.SaveChangesAsync();
            dbContext.Users.Add(client);
            await dbContext.SaveChangesAsync();
            dbContext.Tariffs.Add(tariff);
            await dbContext.SaveChangesAsync();
            dbContext.Orders.Add(order);
            await dbContext.SaveChangesAsync();

            using var httpClient = factory.CreateClient();
            var request = new CompleteOrderRequest(
                new Dictionary<Guid, CompleteOrderItemRequest>
                {
                    [unknownItemId] = new CompleteOrderItemRequest(
                        AcceptedQuantity: 10,
                        RejectedQuantity: 5
                    )
                }
            );
            var response = await httpClient.PostAsJsonAsync(
                $"/api/Orders/{order.Id}/complete",
                request);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
            Assert.Equal("ORDER_ITEM_NOT_FOUND", problem.Code);
            Assert.Equal(OrderStatus.PickedUp, order.Status);
            Assert.Equal(0, order.LedgerEntries.Count);
        }


    [Fact]
        public async Task CompleteOrder_WhenRequestDoesNotContainAllOrderItems_ReturnsBadRequest()
        {
            var clientId = Guid.NewGuid();
            var courierId = Guid.NewGuid();
            var firstOrderItemId = Guid.NewGuid();
            var secondOrderItemId = Guid.NewGuid();
            var tariffId = Guid.NewGuid();
            var uniqueSuffix = Guid.NewGuid().ToString("N");
            var tariff = new Tariff
            {
                Id = tariffId,
                Name = "Integration Test Tariff",
                MonthlyFee = 20m,
                PickupFee = 15m,
                MinimumItems = 5,
                Code = $"TEST-{uniqueSuffix}"
            };
            var client = new User
            {
                Id = clientId,
                Email = $"user-{uniqueSuffix}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "User",
                Role = UserRole.Client,
                CreatedAt = DateTime.UtcNow
            };
            var courier = new User
            {
                Id = courierId,
                Email = $"courier-{uniqueSuffix}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "Courier",
                Role = UserRole.Courier,
                CreatedAt = DateTime.UtcNow
            };
            var orderItems = new List<OrderItem>
            {
                new OrderItem
                {
                    Id = firstOrderItemId,
                    Quantity = 25,
                    PackagingType = PackagingType.MetalCan,
                    DepositPerUnit = 0.50m
                },
                new OrderItem
                {
                    Id = secondOrderItemId,
                    Quantity = 30,
                    PackagingType = PackagingType.PlasticBottle,
                    DepositPerUnit = 0.50m
                }
            };
            var order = CreateTestOrder(clientId, tariff.Id);
            order.CourierId = courierId;
            order.Status = OrderStatus.PickedUp;
            order.OrderItems = orderItems;
            order.TariffFee = tariff.PickupFee;
            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Courier),
                userId: courierId);

            await factory.InitializeDatabaseAsync();
            var dbContext = factory.Services.GetRequiredService<AppDbContext>();
            dbContext.Users.Add(courier);
            await dbContext.SaveChangesAsync();
            dbContext.Users.Add(client);
            await dbContext.SaveChangesAsync();
            dbContext.Tariffs.Add(tariff);
            await dbContext.SaveChangesAsync();
            dbContext.Orders.Add(order);
            await dbContext.SaveChangesAsync();

            using var httpClient = factory.CreateClient();
            var request = new CompleteOrderRequest(
                new Dictionary<Guid, CompleteOrderItemRequest>
                {
                    [firstOrderItemId] = new CompleteOrderItemRequest(
                        AcceptedQuantity: 10,
                        RejectedQuantity: 5
                    )
                }
            );
            var response = await httpClient.PostAsJsonAsync(
                $"/api/Orders/{order.Id}/complete",
                request);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
            Assert.Equal("ORDER_COMPLETION_ITEMS_INCOMPLETE", problem.Code);
            Assert.Equal(OrderStatus.PickedUp, order.Status);
            Assert.Equal(0, order.LedgerEntries.Count);
        }

        [Fact]
        public async Task CompleteOrder_WhenRequestContainsNoItems_ReturnsBadRequest()
        {
            var clientId = Guid.NewGuid();
            var courierId = Guid.NewGuid();
            var itemId = Guid.NewGuid();
            var tariffId = Guid.NewGuid();
            var uniqueSuffix = Guid.NewGuid().ToString("N");
            var tariff = new Tariff
            {
                Id = tariffId,
                Name = "Integration Test Tariff",
                MonthlyFee = 20m,
                PickupFee = 15m,
                MinimumItems = 5,
                Code = $"TEST-{uniqueSuffix}"
            };
            var client = new User
            {
                Id = clientId,
                Email = $"user-{uniqueSuffix}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "User",
                Role = UserRole.Client,
                CreatedAt = DateTime.UtcNow
            };
            var courier = new User
            {
                Id = courierId,
                Email = $"courier-{uniqueSuffix}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "Courier",
                Role = UserRole.Courier,
                CreatedAt = DateTime.UtcNow
            };
            var order = CreateTestOrder(clientId, tariff.Id);
            order.CourierId = courierId;
            order.Status = OrderStatus.PickedUp;
            order.TariffFee = tariff.PickupFee;
            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Courier),
                userId: courierId);

            await factory.InitializeDatabaseAsync();
            var dbContext = factory.Services.GetRequiredService<AppDbContext>();
            dbContext.Users.Add(courier);
            await dbContext.SaveChangesAsync();
            dbContext.Users.Add(client);
            await dbContext.SaveChangesAsync();
            dbContext.Tariffs.Add(tariff);
            await dbContext.SaveChangesAsync();
            dbContext.Orders.Add(order);
            await dbContext.SaveChangesAsync();

            using var httpClient = factory.CreateClient();
            var request = new CompleteOrderRequest(
                new Dictionary<Guid, CompleteOrderItemRequest>
                {
                    [itemId] = new CompleteOrderItemRequest(
                        AcceptedQuantity: 10, 5)
                }
            );
            var response = await httpClient.PostAsJsonAsync(
                $"/api/Orders/{order.Id}/complete",
                request);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
            Assert.Equal("ORDER_HAS_NO_ITEMS", problem.Code);
            Assert.Equal(OrderStatus.PickedUp, order.Status);
            Assert.Equal(0, order.LedgerEntries.Count);
        }

        [Fact]
        public async Task CompleteOrder_WhenAcceptedAndRejectedQuantitiesAreLessThanOrderedQuantity_ReturnsOk()
        {
            var clientId = Guid.NewGuid();
            var courierId = Guid.NewGuid();
            var itemId = Guid.NewGuid();
            var tariffId = Guid.NewGuid();
            var uniqueSuffix = Guid.NewGuid().ToString("N");
            var tariff = new Tariff
            {
                Id = tariffId,
                Name = "Integration Test Tariff",
                MonthlyFee = 20m,
                PickupFee = 15m,
                MinimumItems = 5,
                Code = $"TEST-{uniqueSuffix}"
            };
            var client = new User
            {
                Id = clientId,
                Email = $"user-{uniqueSuffix}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "User",
                Role = UserRole.Client,
                CreatedAt = DateTime.UtcNow
            };
            var courier = new User
            {
                Id = courierId,
                Email = $"courier-{uniqueSuffix}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "Courier",
                Role = UserRole.Courier,
                CreatedAt = DateTime.UtcNow
            };
            var orderItem = new List<OrderItem>
            {
                new OrderItem
                {
                    Id = itemId,
                    PackagingType = PackagingType.ReusableGlassBottle,
                    Quantity = 25,
                    DepositPerUnit = 1.00m
                }
            };
            var order = CreateTestOrder(clientId, tariff.Id);
            order.CourierId = courierId;
            order.Status = OrderStatus.PickedUp;
            order.TariffFee = tariff.PickupFee;
            order.OrderItems = orderItem;
            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Courier),
                userId: courierId);
            await factory.InitializeDatabaseAsync();
            var dbContext = factory.Services.GetRequiredService<AppDbContext>();
            dbContext.Users.Add(courier);
            await dbContext.SaveChangesAsync();
            dbContext.Users.Add(client);
            await dbContext.SaveChangesAsync();
            dbContext.Tariffs.Add(tariff);
            await dbContext.SaveChangesAsync();
            dbContext.Orders.Add(order);
            await dbContext.SaveChangesAsync();

            using var httpClient = factory.CreateClient();
            var request = new CompleteOrderRequest(
                new Dictionary<Guid, CompleteOrderItemRequest>
                {
                    [itemId] = new CompleteOrderItemRequest(
                        AcceptedQuantity: 10, 5)
                }
            );
            var response = await httpClient.PostAsJsonAsync(
                $"/api/Orders/{order.Id}/complete",
                request);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseBody = await response.Content.ReadAsStringAsync();
            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };


            var completedOrder = JsonSerializer.Deserialize<OrderResponse>(
                responseBody,
                jsonOptions
            );

            await using var scope = factory.Services.CreateAsyncScope();

            var updatedDbContext = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            var updatedOrder = await updatedDbContext.Orders
                .Include(o => o.LedgerEntries)
                .AsNoTracking()
                .FirstAsync(o => o.Id == order.Id);
            Assert.Equal(OrderStatus.Completed, completedOrder!.Status);
            Assert.Equal(10, completedOrder.OrderItems[0].AcceptedQuantity);
            Assert.Equal(5, completedOrder.OrderItems[0].RejectedQuantity);
            Assert.Equal(OrderStatus.Completed, updatedOrder.Status);
            Assert.Equal(5, updatedOrder.LedgerEntries.Count);
        }


        [Fact]
        public async Task CompleteOrder_WhenTariffFeeIsMissing_ReturnsBadRequest()
        {
            var clientId = Guid.NewGuid();
            var courierId = Guid.NewGuid();
            var itemId = Guid.NewGuid();
            var tariffId = Guid.NewGuid();
            var uniqueSuffix = Guid.NewGuid().ToString("N");
            var tariff = new Tariff
            {
                Id = tariffId,
                Name = "Integration Test Tariff",
                MonthlyFee = 20m,
                PickupFee = 15m,
                MinimumItems = 5,
                Code = $"TEST-{uniqueSuffix}"
            };
            var client = new User
            {
                Id = clientId,
                Email = $"user-{uniqueSuffix}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "User",
                Role = UserRole.Client,
                CreatedAt = DateTime.UtcNow
            };
            var courier = new User
            {
                Id = courierId,
                Email = $"courier-{uniqueSuffix}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "Courier",
                Role = UserRole.Courier,
                CreatedAt = DateTime.UtcNow
            };
            var orderItems = new List<OrderItem>
            {
                new OrderItem
                {
                    Id = itemId,
                    PackagingType = PackagingType.MetalCan
                }
            };
            var order = CreateTestOrder(clientId, tariff.Id);
            order.CourierId = courierId;
            order.Status = OrderStatus.PickedUp;
            order.TariffFee = null;
            order.OrderItems = orderItems;
            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Courier),
                userId: courierId);

            await factory.InitializeDatabaseAsync();
            var dbContext = factory.Services.GetRequiredService<AppDbContext>();
            dbContext.Users.Add(courier);
            await dbContext.SaveChangesAsync();
            dbContext.Users.Add(client);
            await dbContext.SaveChangesAsync();
            dbContext.Tariffs.Add(tariff);
            await dbContext.SaveChangesAsync();
            dbContext.Orders.Add(order);
            await dbContext.SaveChangesAsync();

            using var httpClient = factory.CreateClient();
            var request = new CompleteOrderRequest(
                new Dictionary<Guid, CompleteOrderItemRequest>
                {
                    [itemId] = new CompleteOrderItemRequest(
                        AcceptedQuantity: 10, 5)
                }
            );
            var response = await httpClient.PostAsJsonAsync(
                $"/api/Orders/{order.Id}/complete",
                request);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
            Assert.Equal("ORDER_TARIFF_FEE_MISSING", problem.Code);
            Assert.Equal(OrderStatus.PickedUp, order.Status);
            Assert.Equal(0, order.LedgerEntries.Count);
        }


    [Fact]
        public async Task CompleteOrder_WhenCourierEarningsExceedPickupFee_CompletesOrder()
        {
            var clientId = Guid.NewGuid();
            var courierId = Guid.NewGuid();
            var itemId = Guid.NewGuid();
            var tariffId = Guid.NewGuid();
            var uniqueSuffix = Guid.NewGuid().ToString("N");
            var tariff = new Tariff
            {
                Id = tariffId,
                Name = "Integration Test Tariff",
                MonthlyFee = 20m,
                PickupFee = 15m,
                MinimumItems = 5,
                Code = $"TEST-{uniqueSuffix}"
            };
            var client = new User
            {
                Id = clientId,
                Email = $"user-{uniqueSuffix}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "User",
                Role = UserRole.Client,
                CreatedAt = DateTime.UtcNow
            };
            var courier = new User
            {
                Id = courierId,
                Email = $"courier-{uniqueSuffix}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "Courier",
                Role = UserRole.Courier,
                CreatedAt = DateTime.UtcNow
            };
            var orderItems = new List<OrderItem>
            {
                new OrderItem
                {
                    Id = itemId,
                    PackagingType = PackagingType.MetalCan,
                    Quantity = 25,
                    DepositPerUnit = 0.50m
                }
            };
            var order = CreateTestOrder(clientId, tariff.Id);
            order.CourierId = courierId;
            order.Status = OrderStatus.PickedUp;
            order.TariffFee = 1.0m;
            order.OrderItems = orderItems;
            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Courier),
                userId: courierId);

            await factory.InitializeDatabaseAsync();
            var dbContext = factory.Services.GetRequiredService<AppDbContext>();
            dbContext.Users.Add(courier);
            await dbContext.SaveChangesAsync();
            dbContext.Users.Add(client);
            await dbContext.SaveChangesAsync();
            dbContext.Tariffs.Add(tariff);
            await dbContext.SaveChangesAsync();
            dbContext.Orders.Add(order);
            await dbContext.SaveChangesAsync();

            using var httpClient = factory.CreateClient();
            var request = new CompleteOrderRequest(
                new Dictionary<Guid, CompleteOrderItemRequest>
                {
                    [itemId] = new CompleteOrderItemRequest(
                        AcceptedQuantity: 1, 0)
                }
            );
            var response = await httpClient.PostAsJsonAsync(
                $"/api/Orders/{order.Id}/complete",
                request);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            await dbContext.Entry(order).ReloadAsync();

            Assert.Equal(OrderStatus.Completed, order.Status);
        }

        [Fact]
        public async Task CompleteOrder_WhenRequestContainsNullItem_ReturnsBadRequest()
        {
            var clientId = Guid.NewGuid();
            var courierId = Guid.NewGuid();
            var itemId = Guid.NewGuid();
            var tariffId = Guid.NewGuid();
            var uniqueSuffix = Guid.NewGuid().ToString("N");
            var tariff = new Tariff
            {
                Id = tariffId,
                Name = "Integration Test Tariff",
                MonthlyFee = 20m,
                PickupFee = 15m,
                MinimumItems = 5,
                Code = $"TEST-{uniqueSuffix}"
            };
            var client = new User
            {
                Id = clientId,
                Email = $"user-{uniqueSuffix}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "User",
                Role = UserRole.Client,
                CreatedAt = DateTime.UtcNow
            };
            var courier = new User
            {
                Id = courierId,
                Email = $"courier-{uniqueSuffix}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "Courier",
                Role = UserRole.Courier,
                CreatedAt = DateTime.UtcNow
            };
            var orderItems = new List<OrderItem>
            {
                new OrderItem
                {
                    Id = itemId,
                    PackagingType = PackagingType.MetalCan,
                    Quantity = 25,
                    DepositPerUnit = 0.50m
                }
            };
            var order = CreateTestOrder(clientId, tariff.Id);
            order.CourierId = courierId;
            order.Status = OrderStatus.PickedUp;
            order.TariffFee = 1.0m;
            order.OrderItems = orderItems;
            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Courier),
                userId: courierId);

            await factory.InitializeDatabaseAsync();
            var dbContext = factory.Services.GetRequiredService<AppDbContext>();
            dbContext.Users.Add(courier);
            await dbContext.SaveChangesAsync();
            dbContext.Users.Add(client);
            await dbContext.SaveChangesAsync();
            dbContext.Tariffs.Add(tariff);
            await dbContext.SaveChangesAsync();
            dbContext.Orders.Add(order);
            await dbContext.SaveChangesAsync();

            using var httpClient = factory.CreateClient();
            var request = new CompleteOrderRequest(
                new Dictionary<Guid, CompleteOrderItemRequest>
                {
                    [itemId] = null
                }
            );
            var response = await httpClient.PostAsJsonAsync(
                $"/api/Orders/{order.Id}/complete",
                request);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
            Assert.Equal("ORDER_COMPLETION_ITEM_NULL", problem.Code);
            Assert.Equal(OrderStatus.PickedUp, order.Status);
            Assert.Equal(0, order.LedgerEntries.Count);
        }

        [Fact]
        public async Task CompleteOrder_WhenRequestContainsEmptyItemId_ReturnsBadRequest()
        {
            var clientId = Guid.NewGuid();
            var itemId = Guid.NewGuid();
            var courierId = Guid.NewGuid();
            var tariffId = Guid.NewGuid();
            var uniqueSuffix = Guid.NewGuid().ToString("N");
            var tariff = new Tariff
            {
                Id = tariffId,
                Name = "Integration Test Tariff",
                MonthlyFee = 20m,
                PickupFee = 15m,
                MinimumItems = 5,
                Code = $"TEST-{uniqueSuffix}"
            };
            var client = new User
            {
                Id = clientId,
                Email = $"user-{uniqueSuffix}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "User",
                Role = UserRole.Client,
                CreatedAt = DateTime.UtcNow
            };
            var courier = new User
            {
                Id = courierId,
                Email = $"courier-{uniqueSuffix}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "Courier",
                Role = UserRole.Courier,
                CreatedAt = DateTime.UtcNow
            };
            var orderItems = new List<OrderItem>
            {
                new OrderItem
                {
                    Id = itemId,
                    PackagingType = PackagingType.MetalCan,
                    Quantity = 25,
                    DepositPerUnit = 0.50m
                }
            };
            var order = CreateTestOrder(clientId, tariff.Id);
            order.CourierId = courierId;
            order.Status = OrderStatus.PickedUp;
            order.TariffFee = 1.0m;
            order.OrderItems = orderItems;
            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Courier),
                userId: courierId);

            await factory.InitializeDatabaseAsync();
            var dbContext = factory.Services.GetRequiredService<AppDbContext>();
            dbContext.Users.Add(courier);
            await dbContext.SaveChangesAsync();
            dbContext.Users.Add(client);
            await dbContext.SaveChangesAsync();
            dbContext.Tariffs.Add(tariff);
            await dbContext.SaveChangesAsync();
            dbContext.Orders.Add(order);
            await dbContext.SaveChangesAsync();

            using var httpClient = factory.CreateClient();
            var request = new CompleteOrderRequest(
                new Dictionary<Guid, CompleteOrderItemRequest>
                {
                    [Guid.Empty] = new CompleteOrderItemRequest(
                        AcceptedQuantity: 1, 0)
                }
            );
            var response = await httpClient.PostAsJsonAsync(
                $"/api/Orders/{order.Id}/complete",
                request);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
            Assert.Equal("ORDER_ITEM_INVALID_ID", problem.Code);
            Assert.Equal(OrderStatus.PickedUp, order.Status);
            Assert.Equal(0, order.LedgerEntries.Count);
        }

        [Fact]
        public async Task CancelOrder_WhenOrderIsCreated_ReturnsOk()
        {
            var clientId = Guid.NewGuid();
            var courierId = Guid.NewGuid();
            var tariffId = Guid.NewGuid();
            var uniqueSuffix = Guid.NewGuid().ToString("N");
            var tariff = new Tariff
            {
                Id = tariffId,
                Name = "Integration Test Tariff",
                MonthlyFee = 20m,
                PickupFee = 15m,
                MinimumItems = 5,
                Code = $"TEST-{uniqueSuffix}"
            };
            var client = new User
            {
                Id = clientId,
                Email = $"user-{uniqueSuffix}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "User",
                Role = UserRole.Client,
                CreatedAt = DateTime.UtcNow
            };
            var order = CreateTestOrder(clientId, tariff.Id);
            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Client),
                userId: clientId);

            await factory.InitializeDatabaseAsync();
            var dbContext = factory.Services.GetRequiredService<AppDbContext>();
            await dbContext.SaveChangesAsync();
            dbContext.Users.Add(client);
            await dbContext.SaveChangesAsync();
            dbContext.Tariffs.Add(tariff);
            await dbContext.SaveChangesAsync();
            dbContext.Orders.Add(order);
            await dbContext.SaveChangesAsync();

            using var httpClient = factory.CreateClient();
            var response = await httpClient.PostAsync($"/api/Orders/{order.Id}/cancel", null);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseBody = await response.Content.ReadAsStringAsync();

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };


            var createdOrder = JsonSerializer.Deserialize<OrderResponse>(
                responseBody,
                jsonOptions
            );
            Assert.Equal(OrderStatus.Cancelled, createdOrder.Status);
        }

        [Fact]
        public async Task CancelOrder_WhenOrderDoesNotExist_ReturnsNotFound()
        {
            var userId = Guid.NewGuid();
            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Client),
                userId: userId);
            await factory.InitializeDatabaseAsync();
            using var scope = factory.Services.CreateScope();
            var orderId = Guid.NewGuid();
            await factory.InitializeDatabaseAsync();
            using var client = factory.CreateClient();
            var response = await client.PostAsync(
                $"/api/Orders/{orderId}/cancel",
                null);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
            Assert.Equal("ORDER_NOT_FOUND", problem.Code);
        }

        [Fact]
        public async Task CancelOrder_WhenOrderBelongsToAnotherClient_ReturnsForbidden()
        {
            var firstClientId = Guid.NewGuid();
            var tariffId = Guid.NewGuid();
            var secondClientId = Guid.NewGuid();
            var owner = new User
            {
                Id = firstClientId,
                Email = $"owner-{firstClientId}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "Owner",
                Role = UserRole.Client,
                CreatedAt = DateTime.UtcNow
            };
            var secondCourier = new User
            {
                Id = secondClientId,
                Email = $"courier-{secondClientId}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Courier",
                LastName = "Courier",
                Role = UserRole.Client,
                CreatedAt = DateTime.UtcNow
            };
            var tariff = new Tariff
            {
                Id = tariffId,
                Name = "Tariff",
                Code = $"TEST-{Guid.NewGuid():N}".ToUpperInvariant()
            };
            var order = CreateTestOrder(firstClientId, tariffId);
            order.CourierId = secondCourier.Id;
            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Courier),
                userId: secondClientId);
            await factory.InitializeDatabaseAsync();
            var dbContext = factory.Services.GetRequiredService<AppDbContext>();
            dbContext.Users.Add(owner);
            await dbContext.SaveChangesAsync();
            dbContext.Users.Add(secondCourier);
            await dbContext.SaveChangesAsync();
            dbContext.Tariffs.Add(tariff);
            await dbContext.SaveChangesAsync();
            dbContext.Orders.Add(order);
            await dbContext.SaveChangesAsync();
            using var httpClient = factory.CreateClient();
            var response = await httpClient.PostAsync($"/api/Orders/{order.Id}/cancel", null);
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task CancelOrder_WhenOrderIsNotCreated_ReturnsConflict()
        {
            var userId = Guid.NewGuid();
            var tariffId = Guid.NewGuid();
            var user = new User
            {
                Id = userId,
                Email = $"owner-{userId}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "Client",
                Role = UserRole.Client,
                CreatedAt = DateTime.UtcNow
            };
            var tariff = new Tariff
            {
                Id = tariffId,
                Name = "Tariff",
                Code = $"TEST-{Guid.NewGuid():N}".ToUpperInvariant()
            };
            var order = CreateTestOrder(userId, tariffId);
            order.Status = OrderStatus.PickedUp;
            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Client),
                userId: userId);
            await factory.InitializeDatabaseAsync();
            var dbContext = factory.Services.GetRequiredService<AppDbContext>();
            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync();
            dbContext.Tariffs.Add(tariff);
            await dbContext.SaveChangesAsync();
            dbContext.Orders.Add(order);
            await dbContext.SaveChangesAsync();
            using var httpClient = factory.CreateClient();
            var response = await httpClient.PostAsync($"/api/Orders/{order.Id}/cancel", null);
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Fact]
        public async Task CancelOrder_WhenUserIsNotClient_ReturnsForbidden()
        {
            var userId = Guid.NewGuid();
            var courierId = Guid.NewGuid();
            var tariffId = Guid.NewGuid();
            var itemId = Guid.NewGuid();
            var user = new User
            {
                Id = userId,
                Email = $"owner-{userId}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "Client",
                Role = UserRole.Client,
                CreatedAt = DateTime.UtcNow
            };
            var courier = new User
            {
                Id = courierId,
                Email = $"courier-{courierId}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Courier",
                LastName = "Courier",
                Role = UserRole.Client,
                CreatedAt = DateTime.UtcNow
            };
            var tariff = new Tariff
            {
                Id = tariffId,
                Name = "Tariff",
                Code = $"TEST-{Guid.NewGuid():N}".ToUpperInvariant()
            };
            var orderitem = new OrderItem
            {
                Id = itemId,
                Quantity = 1,
                PackagingType = PackagingType.MetalCan,
                DepositPerUnit = 0.50m
            };
            var order = CreateTestOrder(userId, tariffId);
            order.Status = OrderStatus.Created;
            order.ClientId = user.Id;
            order.OrderItems.Add(orderitem);
            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Courier),
                userId: courierId);
            await factory.InitializeDatabaseAsync();
            var dbContext = factory.Services.GetRequiredService<AppDbContext>();
            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync();
            dbContext.Users.Add(courier);
            dbContext.Tariffs.Add(tariff);
            await dbContext.SaveChangesAsync();
            dbContext.Orders.Add(order);
            await dbContext.SaveChangesAsync();
            using var httpClient = factory.CreateClient();
            var response = await httpClient.PostAsync($"/api/Orders/{order.Id}/cancel", null);
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task CreateOrder_WhenTariffDoesNotExist_ReturnsNotFound()
        {
            var clientId = Guid.NewGuid();
            var tariffId = Guid.NewGuid();
            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Client),
                userId: clientId);

            await factory.InitializeDatabaseAsync();
            var client = factory.CreateClient();
            var request = new CreateOrderRequest(tariffId, "Street", "City", "02-672", "notes",
                new List<CreateOrderItemRequest>
                {
                    new CreateOrderItemRequest(PackagingType.MetalCan, 10)
                });
            var response = await client.PostAsJsonAsync(
                "/api/orders",
                request);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
            Assert.NotNull(problem);
            Assert.Equal("USER_NOT_FOUND", problem!.Code);
        }

        [Fact]
        public async Task CreateOrder_WhenItemsQuantityIsZero_ReturnsBadRequest()
        {
            var clientId = Guid.NewGuid();
            var tariffId = Guid.NewGuid();
            var client = new User
            {
                Id = clientId,
                Email = $"owner-{clientId}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "Client",
                Role = UserRole.Client,
                CreatedAt = DateTime.UtcNow
            };
            var tariff = new Tariff
            {
                Id = tariffId,
                Name = "Tariff",
                Code = $"TEST-{Guid.NewGuid():N}".ToUpperInvariant()
            };
            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Client),
                userId: clientId);
            await factory.InitializeDatabaseAsync();
            var dbContext = factory.Services.GetRequiredService<AppDbContext>();
            dbContext.Users.Add(client);
            await dbContext.SaveChangesAsync();
            dbContext.Tariffs.Add(tariff);
            await dbContext.SaveChangesAsync();
            using var httpClient = factory.CreateClient();
            var request = new CreateOrderRequest(tariffId, "Street", "City", "02-672", "notes",
                new List<CreateOrderItemRequest>
                {
                    new CreateOrderItemRequest(PackagingType.MetalCan, 0)
                });
            var response = await httpClient.PostAsJsonAsync(
                "/api/orders",
                request);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
            Assert.NotNull(problem);
            Assert.Equal("VALIDATION_ERROR", problem.Code);
        }

        [Fact]
        public async Task CreateOrder_WhenItemsListIsEmpty_ReturnsBadRequest()
        {
            var clientId = Guid.NewGuid();
            var tariffId = Guid.NewGuid();
            var client = new User
            {
                Id = clientId,
                Email = $"owner-{clientId}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "Client",
                Role = UserRole.Client,
                CreatedAt = DateTime.UtcNow
            };
            var tariff = new Tariff
            {
                Id = tariffId,
                Name = "Tariff",
                Code = $"TEST-{Guid.NewGuid():N}".ToUpperInvariant()
            };
            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Client),
                userId: clientId);
            await factory.InitializeDatabaseAsync();
            var dbContext = factory.Services.GetRequiredService<AppDbContext>();
            dbContext.Users.Add(client);
            await dbContext.SaveChangesAsync();
            dbContext.Tariffs.Add(tariff);
            await dbContext.SaveChangesAsync();
            using var httpClient = factory.CreateClient();
            var request = new CreateOrderRequest(tariffId, "Street", "City", "02-672", "notes",
                new List<CreateOrderItemRequest>());
            var response = await httpClient.PostAsJsonAsync(
                "/api/orders",
                request);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
            Assert.NotNull(problem);
            Assert.Equal("VALIDATION_ERROR", problem.Code);
        }

        [Fact]
        public async Task CreateOrder_WhenPostalCodeIsInvalid_ReturnsBadRequest()
        {
            var clientId = Guid.NewGuid();
            var tariffId = Guid.NewGuid();
            var client = new User
            {
                Id = clientId,
                Email = $"owner-{clientId}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "Client",
                Role = UserRole.Client,
                CreatedAt = DateTime.UtcNow
            };
            var tariff = new Tariff
            {
                Id = tariffId,
                Name = "Tariff",
                Code = $"TEST-{Guid.NewGuid():N}".ToUpperInvariant()
            };
            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Client),
                userId: clientId);
            await factory.InitializeDatabaseAsync();
            var dbContext = factory.Services.GetRequiredService<AppDbContext>();
            dbContext.Users.Add(client);
            await dbContext.SaveChangesAsync();
            dbContext.Tariffs.Add(tariff);
            await dbContext.SaveChangesAsync();
            using var httpClient = factory.CreateClient();
            var request = new CreateOrderRequest(tariffId, "Street", "City", "02000000000000", "notes",
                new List<CreateOrderItemRequest>());
            var response = await httpClient.PostAsJsonAsync(
                "/api/orders",
                request);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
            Assert.NotNull(problem);
            Assert.Equal("VALIDATION_ERROR", problem.Code);
        }

        [Fact]
        public async Task CreateOrder_WhenStreetIsMissing_ReturnsBadRequest()
        {
            var clientId = Guid.NewGuid();
            var tariffId = Guid.NewGuid();
            var client = new User
            {
                Id = clientId,
                Email = $"owner-{clientId}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "Client",
                Role = UserRole.Client,
                CreatedAt = DateTime.UtcNow
            };
            var tariff = new Tariff
            {
                Id = tariffId,
                Name = "Tariff",
                Code = $"TEST-{Guid.NewGuid():N}".ToUpperInvariant()
            };
            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Client),
                userId: clientId);
            await factory.InitializeDatabaseAsync();
            var dbContext = factory.Services.GetRequiredService<AppDbContext>();
            dbContext.Users.Add(client);
            await dbContext.SaveChangesAsync();
            dbContext.Tariffs.Add(tariff);
            await dbContext.SaveChangesAsync();
            using var httpClient = factory.CreateClient();
            var request = new CreateOrderRequest(tariffId, "", "City", "02-672", "notes",
                new List<CreateOrderItemRequest>());
            var response = await httpClient.PostAsJsonAsync(
                "/api/orders",
                request);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
            Assert.NotNull(problem);
            Assert.Equal("VALIDATION_ERROR", problem.Code);
        }

        [Fact]
        public async Task CreateOrder_WhenClientDoesNotExist_ReturnsNotFound()
        {
            var clientId = Guid.NewGuid();
            var tariffId = Guid.NewGuid();
            var tariff = new Tariff
            {
                Id = tariffId,
                Name = "Tariff",
                Code = $"TEST-{Guid.NewGuid():N}".ToUpperInvariant()
            };
            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Client),
                userId: clientId);
            await factory.InitializeDatabaseAsync();
            await using var scope = factory.Services.CreateAsyncScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            dbContext.Tariffs.Add(tariff);
            await dbContext.SaveChangesAsync();
            using var httpClient = factory.CreateClient();
            var request = new CreateOrderRequest(tariffId, "Street", "City", "02-672", "notes",
                new List<CreateOrderItemRequest>
                {
                    new CreateOrderItemRequest(PackagingType.MetalCan, 10)
                });
            var response = await httpClient.PostAsJsonAsync(
                "/api/orders",
                request);
            var responseBody = await response.Content.ReadAsStringAsync();
            Console.WriteLine(responseBody);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
            Assert.NotNull(problem);
            Assert.Equal("USER_NOT_FOUND", problem.Code);
        }

        [Fact]
        public async Task CreateOrder_WhenUserIsNotClient_ReturnsForbidden()
        {
            var userId = Guid.NewGuid();
            var courierId = Guid.NewGuid();
            var tariffId = Guid.NewGuid();
            var user = new User
            {
                Id = userId,
                Email = $"owner-{userId}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "Client",
                Role = UserRole.Client,
                CreatedAt = DateTime.UtcNow
            };
            var courier = new User
            {
                Id = courierId,
                Email = $"courier-{courierId}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Courier",
                LastName = "Courier",
                Role = UserRole.Courier,
                CreatedAt = DateTime.UtcNow
            };
            var tariff = new Tariff
            {
                Id = tariffId,
                Name = "Tariff",
                Code = $"TEST-{Guid.NewGuid():N}".ToUpperInvariant()
            };
            var order = CreateTestOrder(userId, tariffId);
            order.Status = OrderStatus.Created;
            order.ClientId = user.Id;
            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Courier),
                userId: courierId);
            await factory.InitializeDatabaseAsync();
            var dbContext = factory.Services.GetRequiredService<AppDbContext>();
            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync();
            dbContext.Users.Add(courier);
            dbContext.Tariffs.Add(tariff);
            await dbContext.SaveChangesAsync();
            dbContext.Orders.Add(order);
            await dbContext.SaveChangesAsync();
            using var httpClient = factory.CreateClient();
            var request = new CreateOrderRequest(tariffId, "Street", "City", "02-672", "notes",
                new List<CreateOrderItemRequest>
                {
                    new CreateOrderItemRequest(PackagingType.MetalCan, 10)
                });
            var response = await httpClient.PostAsJsonAsync("/api/orders", request);
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();
            Assert.NotNull(problem);
            Assert.Equal("CLIENT_ROLE_REQUIRED", problem.Code);
        }

        [Fact]
        public async Task TakeOrder_WhenCourierDoesNotExist_ReturnsNotFound()
        {
            var courierId = Guid.NewGuid();
            var clientId = Guid.NewGuid();
            var uniqueSuffix = Guid.NewGuid().ToString("N");

            var tariff = new Tariff
            {
                Id = Guid.NewGuid(),
                Name = "Integration Test Tariff",
                MonthlyFee = 20m,
                PickupFee = 15m,
                MinimumItems = 5,
                Code = $"TEST-{uniqueSuffix}"
            };

            var client = new User
            {
                Id = clientId,
                Email = $"client-{uniqueSuffix}@test.com",
                PasswordHash = "test-password-hash",
                FirstName = "Test",
                LastName = "Client",
                Role = UserRole.Client,
                CreatedAt = DateTime.UtcNow
            };

            var order = CreateTestOrder(clientId, tariff.Id);

            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Courier),
                userId: courierId);

            await factory.InitializeDatabaseAsync();

            using var scope = factory.Services.CreateScope();

            var dbContext = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            dbContext.Users.Add(client);
            await dbContext.SaveChangesAsync();

            dbContext.Tariffs.Add(tariff);
            await dbContext.SaveChangesAsync();

            dbContext.Orders.Add(order);
            await dbContext.SaveChangesAsync();

            using var httpClient = factory.CreateClient();

            var response = await httpClient.PostAsync(
                $"/api/Orders/{order.Id}/take",
                null);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var problem = await response.Content
                .ReadFromJsonAsync<ApiProblemDetails>();

            Assert.NotNull(problem);
            Assert.Equal("COURIER_NOT_FOUND", problem.Code);
        }

        [Fact]
        public async Task TakeOrder_WhenOrderIdIsEmpty_ReturnsBadRequest()
        {
            var userId = Guid.NewGuid();
            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Courier),
                userId: userId);
            await factory.InitializeDatabaseAsync();
            using var scope = factory.Services.CreateScope();
            var orderId = Guid.Empty;
            await factory.InitializeDatabaseAsync();
            using var httpClient = factory.CreateClient();
            var response = await httpClient.PostAsync(
                $"/api/Orders/{orderId}/take",
                null);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var problem = await response.Content
                .ReadFromJsonAsync<ApiProblemDetails>();

            Assert.NotNull(problem);
            Assert.Equal("ORDER_INVALID_ID", problem.Code);
        }

        [Fact]
        public async Task TakeOrder_WhenUserIdIsEmpty_ReturnsUnauthorized()
        {
            var userId = Guid.Empty;
            await using var factory = new CustomWebApplicationFactory(
                _postgresFixture.ConnectionString,
                _ => { },
                role: nameof(UserRole.Courier),
                userId: userId);
            await factory.InitializeDatabaseAsync();
            using var scope = factory.Services.CreateScope();
            var orderId = Guid.NewGuid();
            await factory.InitializeDatabaseAsync();
            using var httpClient = factory.CreateClient();
            var response = await httpClient.PostAsync(
                $"/api/Orders/{orderId}/take",
                null);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var problem = await response.Content.ReadFromJsonAsync<ApiProblemDetails>();

            Assert.NotNull(problem);
            Assert.Equal("COURIER_INVALID_ID", problem.Code);
        }

        [Fact]
        public async Task PickupOrder_WhenOrderIsAssignedToCourier_ReturnsOk()
        {
            var context = await CreatePickupTestContextAsync();

            using var factory = context.Factory;
            using var client = context.Client;

            var response = await client.PostAsync(
                $"/api/Orders/{context.Order.Id}/pickup",
                null);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<OrderResponse>(
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    Converters = { new JsonStringEnumConverter() }
                });

            Assert.NotNull(result);
            Assert.Equal(OrderStatus.PickedUp, result.Status);
            Assert.NotNull(result.PickedUpAt);
            Assert.Equal(context.CourierId, context.Order.CourierId);
        }

        [Fact]
        public async Task PickupOrder_WhenOrderIdIsEmpty_ReturnsBadRequest()
        {
            var context = await CreatePickupTestContextAsync();

            using var factory = context.Factory;
            using var client = context.Client;

            var response = await client.PostAsync(
                $"/api/Orders/{Guid.Empty}/pickup",
                null);

            await AssertProblemCodeAsync(
                response,
                HttpStatusCode.BadRequest,
                "ORDER_INVALID_ID");
        }

        [Fact]
        public async Task PickupOrder_WhenCourierIdIsEmpty_ReturnsBadRequest()
        {
            var (factory, client, order, _, _) =
                await CreatePickupTestContextAsync(
                    tokenUserId: Guid.Empty);

            await using (factory)
            {
                var response = await client.PostAsync(
                    $"/api/orders/{order.Id}/pickup",
                    null);

                await AssertProblemCodeAsync(
                    response,
                    HttpStatusCode.BadRequest,
                    "COURIER_INVALID_ID");
            }
        }

        [Fact]
        public async Task PickupOrder_WhenOrderDoesNotExist_ReturnsNotFound()
        {
            var (factory, client, _, _, _) =
                await CreatePickupTestContextAsync();

            await using (factory)
            {
                var response = await client.PostAsync(
                    $"/api/orders/{Guid.NewGuid()}/pickup",
                    null);

                await AssertProblemCodeAsync(
                    response,
                    HttpStatusCode.NotFound,
                    "ORDER_NOT_FOUND");
            }
        }

        [Fact]
        public async Task PickupOrder_WhenCourierDoesNotExist_ReturnsNotFound()
        {
            var (factory, client, order, _, _) =
                await CreatePickupTestContextAsync(
                    createAuthenticatedUser: false);

            await using (factory)
            {
                var response = await client.PostAsync(
                    $"/api/orders/{order.Id}/pickup",
                    null);

                await AssertProblemCodeAsync(
                    response,
                    HttpStatusCode.NotFound,
                    "COURIER_NOT_FOUND");
            }
        }

        [Fact]
        public async Task PickupOrder_WhenUserIsNotCourier_ReturnsForbidden()
        {
            var (factory, client, order, _, _) =
                await CreatePickupTestContextAsync(
                    authRole: UserRole.Client);

            await using (factory)
            {
                var response = await client.PostAsync(
                    $"/api/orders/{order.Id}/pickup",
                    null);

                Assert.Equal(
                    HttpStatusCode.Forbidden,
                    response.StatusCode);
            }
        }

        [Fact]
        public async Task PickupOrder_WhenOrderIsNotAssigned_ReturnsConflict()
        {
            var (factory, client, order, _, _) =
                await CreatePickupTestContextAsync(
                    orderStatus: OrderStatus.Created);

            await using (factory)
            {
                var response = await client.PostAsync(
                    $"/api/orders/{order.Id}/pickup",
                    null);

                await AssertProblemCodeAsync(
                    response,
                    HttpStatusCode.Conflict,
                    "ORDER_NOT_AVAILABLE_FOR_PICKUP");
            }
        }

        [Fact]
        public async Task PickupOrder_WhenOrderIsAssignedToAnotherCourier_ReturnsForbidden()
        {
            var anotherCourierId = Guid.NewGuid();

            var (factory, client, order, _, _) =
                await CreatePickupTestContextAsync(
                    assignedCourierId: anotherCourierId);

            await using (factory)
            {
                var response = await client.PostAsync(
                    $"/api/orders/{order.Id}/pickup",
                    null);

                await AssertProblemCodeAsync(
                    response,
                    HttpStatusCode.Forbidden,
                    "ORDER_ASSIGNED_TO_ANOTHER_COURIER");
            }
        }
    }
