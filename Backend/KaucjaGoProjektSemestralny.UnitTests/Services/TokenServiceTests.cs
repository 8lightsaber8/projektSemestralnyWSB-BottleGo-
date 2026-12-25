using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using KaucjaGoProjektSemestralny.Enums;
using Microsoft.IdentityModel.Tokens;
using KaucjaGoProjektSemestralny.Configuration;
using KaucjaGoProjektSemestralny.Services;
using Microsoft.Extensions.Options;

namespace KaucjaGoProjektSemestralny.UnitTests.Services;

public class TokenServiceTests
{
    private readonly IOptions<JwtOptions> _jwtOptions;
    private readonly TokenService _tokenService;

    public TokenServiceTests()
    {
        JwtOptions jwtOptions = new JwtOptions
        {
            Issuer = "testIssuer",
            Audience = "testAudience",
            SecretKey = "test-secret-key-with-at-least-32-bytes"
        };
        _jwtOptions = Options.Create(jwtOptions);
        _tokenService = new TokenService(_jwtOptions);
    }

    private TokenValidationParameters CreateValidationParameters(string secretKey)
    {
        return new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = _jwtOptions.Value.Issuer,
            ValidateAudience = true,
            ValidAudience = _jwtOptions.Value.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey =
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
            ValidateLifetime = true,
        };
    }

    [Fact]
    public void GenerateToken_ReturnsValidToken()
    {
        Guid userId = Guid.NewGuid();
        string email = "test@gmail.com";
        var role = UserRole.Client;
        DateTime timeBeforeGeneration = DateTime.UtcNow;
        var result = _tokenService.GenerateToken(userId, email, role);
        DateTime timeAfterGeneration = DateTime.UtcNow;
        Assert.NotEmpty(result.Token);
        Assert.InRange(
            result.ExpiresAt,
            timeBeforeGeneration.AddHours(3),
            timeAfterGeneration.AddHours(3));
        JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
        JwtSecurityToken jwtToken = handler.ReadJwtToken(result.Token);
        Assert.Equal(
            userId.ToString(),
            jwtToken.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
        Assert.Equal(
            email,
            jwtToken.Claims.First(c => c.Type == ClaimTypes.Email).Value);
        Assert.Equal(
            role.ToString(),
            jwtToken.Claims.First(c => c.Type == ClaimTypes.Role).Value);
        Assert.Equal(_jwtOptions.Value.Issuer, jwtToken.Issuer);
        Assert.Contains(_jwtOptions.Value.Audience, jwtToken.Audiences);
    }

    [Fact]
    public void GenerateToken_ContainsCorrectUserIdClaim()
    {
        Guid userId = Guid.NewGuid();
        string email = "test@gmail.com";
        var role = UserRole.Client;
        var result = _tokenService.GenerateToken(userId, email, role);
        Assert.NotEmpty(result.Token);
        JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
        JwtSecurityToken jwtToken = handler.ReadJwtToken(result.Token);
        Assert.Equal(
            userId.ToString(),
            jwtToken.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
    }

    [Fact]
    public void GenerateToken_ContainsCorrectEmailClaim()
    {
        Guid userId = Guid.NewGuid();
        string email = "test@gmail.com";
        var role = UserRole.Client;
        var result = _tokenService.GenerateToken(userId, email, role);
        Assert.NotEmpty(result.Token);
        JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
        JwtSecurityToken jwtToken = handler.ReadJwtToken(result.Token);
        Assert.Equal(
            email,
            jwtToken.Claims.First(c => c.Type == ClaimTypes.Email).Value);
    }

    [Fact]
    public void GenerateToken_ContainsCorrectRoleClaim()
    {
        Guid userId = Guid.NewGuid();
        string email = "test@gmail.com";
        var role = UserRole.Client;
        var result = _tokenService.GenerateToken(userId, email, role);
        Assert.NotEmpty(result.Token);
        JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
        JwtSecurityToken jwtToken = handler.ReadJwtToken(result.Token);

        Assert.Equal(
            role.ToString(),
            jwtToken.Claims.First(c => c.Type == ClaimTypes.Role).Value);
    }

    [Fact]
    public void GenerateToken_ContainsCorrectIssuerAndAudience()
    {
        Guid userId = Guid.NewGuid();
        string email = "test@gmail.com";
        var role = UserRole.Client;
        var result = _tokenService.GenerateToken(userId, email, role);
        Assert.NotEmpty(result.Token);
        JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
        JwtSecurityToken jwtToken = handler.ReadJwtToken(result.Token);
        Assert.Equal(_jwtOptions.Value.Issuer, jwtToken.Issuer);
        Assert.Contains(_jwtOptions.Value.Audience, jwtToken.Audiences);
    }

    [Fact]
    public void GenerateToken_WithCorrectSecretKey_PassesValidation()
    {
        Guid userId = Guid.NewGuid();
        var role = UserRole.Client;
        string email = "test@gmail.com";
        var result = _tokenService.GenerateToken(userId, email, role);
        Assert.NotEmpty(result.Token);
        JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
        ClaimsPrincipal principal = handler.ValidateToken(
            result.Token,
            CreateValidationParameters(_jwtOptions.Value.SecretKey),
            out SecurityToken validatedToken);
        Assert.NotNull(principal);
        Assert.NotNull(validatedToken);
    }

    [Fact]
    public void GenerateToken_WithIncorrectSecretKey_FailsValidation()
    {

        Guid userId = Guid.NewGuid();
        var role = UserRole.Client;
        string email = "test@gmail.com";
        var result = _tokenService.GenerateToken(userId, email, role);
        var handler = new JwtSecurityTokenHandler();
        Assert.Throws<SecurityTokenSignatureKeyNotFoundException>(() =>
            handler.ValidateToken(
                result.Token,
                CreateValidationParameters("secret"),
                out SecurityToken validatedToken));
    }
}
