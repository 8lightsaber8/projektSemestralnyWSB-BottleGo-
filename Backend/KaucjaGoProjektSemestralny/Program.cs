using System.Text;
using KaucjaGoProjektSemestralny.Data;
using KaucjaGoProjektSemestralny.Services;
using KaucjaGoProjektSemestralny.Interfaces;
using KaucjaGoProjektSemestralny.Repositories;
using KaucjaGoProjektSemestralny.Common.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using KaucjaGoProjektSemestralny.Configuration;
using KaucjaGoProjektSemestralny.Optionals;
using KaucjaGoProjektSemestralny.Entities;
using Newtonsoft.Json.Converters;
using KaucjaGoProjektSemestralny.Middlewares;
using Microsoft.AspNetCore.Identity;

const string FrontendCorsPolicy = "Frontend";

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddProblemDetails();

var jwtOptions = builder.Configuration
                     .GetSection("Jwt")
                     .Get<JwtOptions>()
                 ?? throw new InvalidOperationException("JWT configuration is missing.");
var configurationRoot = (IConfigurationRoot)builder.Configuration;

foreach (var provider in configurationRoot.Providers)
{
    if (provider.TryGet("Jwt:SecretKey", out var value))
    {
        Console.WriteLine(
            $"JWT provider: {provider.GetType().Name}, " +
            $"SecretKey length: {Encoding.UTF8.GetByteCount(value ?? "")}");
    }
}

Console.WriteLine(
    $"Final JWT SecretKey length: " +
    $"{Encoding.UTF8.GetByteCount(jwtOptions.SecretKey)}");
if (string.IsNullOrWhiteSpace(jwtOptions.SecretKey) ||
    Encoding.UTF8.GetByteCount(jwtOptions.SecretKey) < 32)
{
    throw new InvalidOperationException("JWT SecretKey must contain at least 32 bytes.");
}
builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy =>
    {
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtOptions.SecretKey))
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITariffRepository, TariffRepository>();
builder.Services.AddScoped<ITariffService, TariffService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection("Jwt"));
builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .ToDictionary(
                    x => x.Key,
                    x => x.Value!.Errors
                        .Select(error => error.ErrorMessage)
                        .ToArray()
                );

            var problem = new ApiProblemDetails
            {
                Title = "Validation failed",
                Status = StatusCodes.Status400BadRequest,
                Code = "VALIDATION_ERROR",
                Detail = "One or more validation errors occurred.",
                Instance = context.HttpContext.Request.Path,
                Errors = errors
            };

            return new BadRequestObjectResult(problem);
        };
    })
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.Converters.Add(
            new OptionalJsonConverter()
        );

        options.SerializerSettings.Converters.Add(
            new StringEnumConverter()
        );
    });
var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();
app.UseCors(FrontendCorsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
public partial class Program { }

