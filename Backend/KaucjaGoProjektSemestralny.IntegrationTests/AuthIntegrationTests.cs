using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using KaucjaGoProjektSemestralny.Data;
using KaucjaGoProjektSemestralny.Dtos.Tariffs;
using KaucjaGoProjektSemestralny.Enums;
using KaucjaGoProjektSemestralny.Common.Results;
using KaucjaGoProjektSemestralny.Dtos;
using KaucjaGoProjektSemestralny.Entities;
using KaucjaGoProjektSemestralny.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KaucjaGoProjektSemestralny.Dtos.Auth;
using Microsoft.Extensions.DependencyInjection;

namespace KaucjaGoProjektSemestralny.IntegrationTests;

public class AuthIntegrationTests : IClassFixture<PostgresFixture>
{
    private readonly PostgresFixture _postgresFixture;

    public AuthIntegrationTests(PostgresFixture postgresFixture)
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
        Guid? userId = null,
        bool useTestAuth = true
    )
    {
        var factory = new CustomWebApplicationFactory(
            _postgresFixture.ConnectionString,
            _ => { },
            role,
            isAuthenticated,
            userId,
            useTestAuth);

        await factory.InitializeDatabaseAsync();

        return factory;
    }

    [Fact]
    public async Task Register_AsAnonymous_ReturnsCreated()
    {
        var email = $"test-{Guid.NewGuid():N}@example.com";
        await using var factory = await CreateFactoryAsync(isAuthenticated: false);
        var regRequest = new RegisterRequest(email, "password123", "test", "lastName", "+4812345678",
            UserRole.Client);
        using var httpClient = factory.CreateClient();

        var response = await httpClient.PostAsJsonAsync("/api/auth/register", regRequest);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new JsonStringEnumConverter());

        var responseReg = await response.Content.ReadFromJsonAsync<AuthResponse>(options);
        Assert.NotNull(responseReg);
        Assert.NotEmpty(responseReg.Token);
        Assert.Equal(email, responseReg.User.Email);
        Assert.Equal(UserRole.Client, responseReg.User.Role);
        Assert.True(responseReg.ExpiresAt > DateTime.UtcNow);
        using var scope = factory.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var savedUser = await dbContext.Users
            .FirstOrDefaultAsync(t => t.Email == email);
        Assert.NotNull(savedUser);
        Assert.Equal(responseReg.User.Id, savedUser.Id);
        Assert.Equal(responseReg.User.Email, savedUser.Email);
        Assert.Equal(responseReg.User.Role, savedUser.Role);
        Assert.False(string.IsNullOrWhiteSpace(savedUser.PasswordHash));
    }

    [Fact]
    public async Task Register_DuplicateEmail_ReturnsConflict()
    {
        var email = $"test-{Guid.NewGuid():N}@example.com";

        var user = new RegisterRequest(email, "password123", "test", "lastName", "+4812345678", UserRole.Client);
        await using var factory = await CreateFactoryAsync();
        using var httpClient = factory.CreateClient();

        var response = await httpClient.PostAsJsonAsync("/api/auth/register", user);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var secondResponse = await httpClient.PostAsJsonAsync("/api/auth/register", user);

        await AssertProblemCodeAsync(
            secondResponse,
            HttpStatusCode.Conflict,
            "USER_EMAIL_ALREADY_EXISTS");
    }

    [Fact]
    public async Task Register_InvalidRole_ReturnsBadRequest()
    {
        var email = $"test-{Guid.NewGuid():N}@example.com";
        var user = new RegisterRequest(email, "password123", "test", "lastName", "+4812345678", UserRole.Admin);
        await using var factory = await CreateFactoryAsync(isAuthenticated: false);
        using var httpClient = factory.CreateClient();
        var response = await httpClient.PostAsJsonAsync("/api/auth/register", user);
        await AssertProblemCodeAsync(response, HttpStatusCode.BadRequest, "USER_INVALID_ROLE");
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsOk()
    {
        var email = $"test-{Guid.NewGuid():N}@example.com";
        var user = new RegisterRequest(email, "password123", "test", "lastName", "+4812345678", UserRole.Client);
        await using var factory = await CreateFactoryAsync();
        using var httpClient = factory.CreateClient();
        var register = await httpClient.PostAsJsonAsync("/api/auth/register", user);
        Assert.Equal(HttpStatusCode.Created, register.StatusCode);
        var loginRequest = new LoginRequest(email, "password123");
        var loginResponse = await httpClient.PostAsJsonAsync("/api/auth/login", loginRequest);
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new JsonStringEnumConverter());

        var responseReg = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>(options);
        Assert.NotNull(responseReg);
        Assert.NotNull(responseReg.User);
        Assert.Equal(email, responseReg.User.Email);
        Assert.Equal(UserRole.Client, responseReg.User.Role);
        Assert.True(responseReg.ExpiresAt > DateTime.UtcNow);
        Assert.NotEmpty(responseReg.Token);
    }

    [Fact]
    public async Task Login_InvalidCredentials_ReturnsBadRequest()
    {
        var email = $"test-{Guid.NewGuid():N}@example.com";
        var user = new RegisterRequest(email, "password123", "test", "lastName", "+4812345678", UserRole.Client);
        await using var factory = await CreateFactoryAsync();
        using var httpClient = factory.CreateClient();
        var register = await httpClient.PostAsJsonAsync("/api/auth/register", user);
        Assert.Equal(HttpStatusCode.Created, register.StatusCode);
        var loginRequest = new LoginRequest(email, "wrongPassword123");
        var loginResponse = await httpClient.PostAsJsonAsync("/api/auth/login", loginRequest);
        await AssertProblemCodeAsync(loginResponse, HttpStatusCode.BadRequest, "INVALID_CREDENTIALS");
    }


    [Fact]
    public async Task GetMe_ValidToken_ReturnsOk()
    {
        var email = $"test-{Guid.NewGuid():N}@example.com";
        var user = new RegisterRequest(
            email,
            "password123",
            "test",
            "lastName",
            "+4812345678",
            UserRole.Client);

        await using var factory = await CreateFactoryAsync(
            useTestAuth: false);
        using var httpClient = factory.CreateClient();

        var register = await httpClient.PostAsJsonAsync("/api/auth/register", user);

        Assert.Equal(HttpStatusCode.Created, register.StatusCode);

        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new JsonStringEnumConverter());

        var authResponse = await register.Content.ReadFromJsonAsync<AuthResponse>(options);

        Assert.NotNull(authResponse);
        Assert.NotEmpty(authResponse.Token);

        httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", authResponse.Token);

        var getMeResponse = await httpClient.GetAsync("/api/auth/me");
        var responseBody = await getMeResponse.Content.ReadAsStringAsync();


        Assert.Equal(HttpStatusCode.OK, getMeResponse.StatusCode);

        var me = await getMeResponse.Content.ReadFromJsonAsync<UserResponse>(options);

        Assert.NotNull(me);
        Assert.Equal(email, me.Email);
        Assert.Equal(UserRole.Client, me.Role);
    }

    [Fact]
    public async Task GetMe_Unauthorized_ReturnsUnauthorized()
    {
        await using var factory = await CreateFactoryAsync(isAuthenticated: false);
        using var httpClient = factory.CreateClient();

        var response = await httpClient.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
