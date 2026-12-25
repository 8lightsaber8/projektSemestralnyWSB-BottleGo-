using System.Security.Claims;
using System.Text.Encodings.Web;
using KaucjaGoProjektSemestralny.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace KaucjaGoProjektSemestralny.IntegrationTests.Infrastructure;

public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly Action<IServiceCollection> _configureTestServices;
    private readonly string _role;
    private readonly bool _isAuthenticated;
    private readonly Guid _userId;
    private readonly string _connectionString;
    private readonly bool _useTestAuth;

    public CustomWebApplicationFactory(
        string connectionString,
        Action<IServiceCollection> configureTestServices,
        string role = "Admin",
        bool isAuthenticated = true,
        Guid? userId = null,
        bool useTestAuth = true)
    {
        _connectionString = connectionString;
        _configureTestServices = configureTestServices;
        _role = role;
        _isAuthenticated = isAuthenticated;
        _userId = userId ?? Guid.NewGuid();
        _useTestAuth = useTestAuth;
    }
    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.ConfigureHostConfiguration(configuration =>
        {
            configuration.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["Jwt:SecretKey"] =
                        "194b8471aab6bf251405b739e3f3a0b9c92a66b6749e7ac6600d6854f2970cf522",
                    ["Jwt:Issuer"] = "BottleGo.Tests",
                    ["Jwt:Audience"] = "BottleGo.Tests"
                });
        });

        return base.CreateHost(builder);
    }
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        builder.ConfigureAppConfiguration((context, configuration) =>
        {
            configuration.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["Jwt:SecretKey"] =
                        "194b8471aab6bf251405b739e3f3a0b9c92a66b6749e7ac6600d6854f2970cf522",
                    ["Jwt:Issuer"] = "BottleGo.Tests",
                    ["Jwt:Audience"] = "BottleGo.Tests"
                });
        });

        builder.UseEnvironment("Testing");

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<AppDbContext>();

            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(_connectionString));

            _configureTestServices(services);
            if (_useTestAuth)
            {
                services
                    .AddAuthentication(options =>
                    {
                        options.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                        options.DefaultChallengeScheme = TestAuthHandler.SchemeName;
                        options.DefaultScheme = TestAuthHandler.SchemeName;
                    })
                    .AddScheme<TestAuthOptions, TestAuthHandler>(
                        TestAuthHandler.SchemeName,
                        options =>
                        {
                            options.UserId = _userId;
                            options.Role = _role;
                            options.IsAuthenticated = _isAuthenticated;
                        });
            }
        });
    }

    public async Task InitializeDatabaseAsync()
    {
        using var scope = Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        await dbContext.Database.MigrateAsync();
    }
}

public sealed class TestAuthHandler : AuthenticationHandler<TestAuthOptions>
{
    public const string SchemeName = "Test";

    public TestAuthHandler(
        IOptionsMonitor<TestAuthOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Options.IsAuthenticated)
            return Task.FromResult(AuthenticateResult.NoResult());

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, Options.UserId.ToString()),
            new Claim(ClaimTypes.Email, "user@test.com"),
            new Claim(ClaimTypes.Role, Options.Role)
        };

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}

public sealed class TestAuthOptions : AuthenticationSchemeOptions
{
    public Guid UserId { get; set; } = Guid.NewGuid();
    public string Role { get; set; } = "Admin";
    public bool IsAuthenticated { get; set; } = true;
}
