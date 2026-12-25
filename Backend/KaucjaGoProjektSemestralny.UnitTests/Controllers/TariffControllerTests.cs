using System.Reflection;
using KaucjaGoProjektSemestralny.Common.Results;
using KaucjaGoProjektSemestralny.Controllers;
using KaucjaGoProjektSemestralny.Dtos.Tariffs;
using KaucjaGoProjektSemestralny.Enums;
using KaucjaGoProjektSemestralny.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Moq;

namespace KaucjaGoProjektSemestralny.UnitTests.Controllers;

public class TariffControllerTests
{
    private readonly TariffController _controller;
    private readonly Mock<ITariffService> _tariffService;

    public TariffControllerTests()
    {
        _tariffService = new Mock<ITariffService>();
        _controller = new TariffController(_tariffService.Object);
    }

    private CreateTariffRequest CreateTariffRequest() =>
        new CreateTariffRequest("BASIC", "testName1", 200, 300, 20);

    private TariffResponse CreateTariffResponse() =>
        new TariffResponse(Guid.NewGuid(), "PREMIUM", "testName", 100, 200, 10);

    private Result<TariffResponse> CreateSuccessResult() =>
        Result<TariffResponse>.Success(CreateTariffResponse());

    private Result<TariffResponse> CreateFailureResult(ResultStatus status, string error, string code) =>
        Result<TariffResponse>.Failure(status, error, code);

    [Fact]
    public async Task CreateAsync_WhenRequestIsValid_ReturnsCreatedAtRoute()
    {
        var request = CreateTariffRequest();
        _tariffService
            .Setup(service => service.CreateAsync(request))
            .ReturnsAsync(CreateSuccessResult());
        var result = await _controller.CreateAsync(request);
        var createdResult = Assert.IsType<CreatedAtRouteResult>(result.Result);
        var response = Assert.IsType<TariffResponse>(createdResult.Value);
        Assert.Equal("GetTariffById", createdResult.RouteName);
        Assert.Equal(response.Id, createdResult.RouteValues!["id"]);
        Assert.Equal("PREMIUM", response.Code);
        Assert.Equal("testName", response.Name);
        Assert.Equal(100, response.MonthlyFeeMinor);
        Assert.Equal(200, response.PickupFeeMinor);
        Assert.Equal(10, response.MinimumItems);
        _tariffService
            .Verify(service => service.CreateAsync(request), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenServiceReturnsInvalidRequest_ReturnsBadRequest()
    {
        var request = CreateTariffRequest();
        _tariffService
            .Setup(service => service.CreateAsync(request))
            .ReturnsAsync(CreateFailureResult(ResultStatus.InvalidRequest, "Bad Request", "INVALID_REQUEST"));
        var result = await _controller.CreateAsync(request);
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        var problem = Assert.IsType<ApiProblemDetails>(badRequestResult.Value);
        Assert.Equal("Bad Request", problem.Title);
        Assert.Equal(StatusCodes.Status400BadRequest, problem.Status);
        Assert.Equal("INVALID_REQUEST", problem.Code);
        _tariffService
            .Verify(service => service.CreateAsync(request), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenServiceReturnsConflict_ReturnsConflict()
    {
        var request = CreateTariffRequest();
        _tariffService
            .Setup(service => service.CreateAsync(request))
            .ReturnsAsync(CreateFailureResult(ResultStatus.Conflict, "Conflict", "CONFLICT"));
        var result = await _controller.CreateAsync(request);
        var conflictResult = Assert.IsType<ConflictObjectResult>(result.Result);
        var problem = Assert.IsType<ApiProblemDetails>(conflictResult.Value);
        Assert.Equal("Conflict", problem.Title);
        Assert.Equal(StatusCodes.Status409Conflict, problem.Status);
        Assert.Equal("CONFLICT", problem.Code);
        _tariffService
            .Verify(service => service.CreateAsync(request), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenServiceReturnsForbidden_ReturnsForbidden()
    {
        var request = CreateTariffRequest();
        _tariffService
            .Setup(service => service.CreateAsync(request))
            .ReturnsAsync(CreateFailureResult(ResultStatus.Forbidden, "Forbidden", "FORBIDDEN"));
        var result = await _controller.CreateAsync(request);
        var forbidResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status403Forbidden, forbidResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(forbidResult.Value);
        Assert.Equal("Forbidden", problem.Title);
        Assert.Equal("FORBIDDEN", problem.Code);
        _tariffService
            .Verify(service => service.CreateAsync(request), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenServiceReturnsNotFound_ReturnsNotFound()
    {
        var request = CreateTariffRequest();
        _tariffService
            .Setup(service => service.CreateAsync(request))
            .ReturnsAsync(CreateFailureResult(ResultStatus.NotFound, "Resource not found", "NOT_FOUND"));
        var result = await _controller.CreateAsync(request);
        var notFoundObjectResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status404NotFound, notFoundObjectResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(notFoundObjectResult.Value);
        Assert.Equal("Resource not found", problem.Title);
        Assert.Equal("NOT_FOUND", problem.Code);
        _tariffService
            .Verify(service => service.CreateAsync(request), Times.Once);
    }

    [Fact]
    public async Task GetAsync_WhenTariffExists_ReturnsOk()
    {
        var tariffResponse = CreateTariffResponse();
        _tariffService
            .Setup(x => x.GetByIdAsync(tariffResponse.Id))
            .ReturnsAsync(CreateSuccessResult());
        var result = await _controller.GetAsync(tariffResponse.Id);
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
        var response = Assert.IsType<TariffResponse>(okResult.Value);
        Assert.Equal("PREMIUM", response.Code);
        Assert.Equal("testName", response.Name);
        Assert.Equal(100, response.MonthlyFeeMinor);
        Assert.Equal(200, response.PickupFeeMinor);
        Assert.Equal(10, response.MinimumItems);
        _tariffService
            .Verify(service => service.GetByIdAsync(tariffResponse.Id), Times.Once);
    }

    [Fact]
    public async Task GetAsync_WhenTariffDoesNotExist_ReturnsNotFound()
    {
        var tariffResponse = CreateTariffResponse();
        _tariffService
            .Setup(x => x.GetByIdAsync(tariffResponse.Id))
            .ReturnsAsync(CreateFailureResult(ResultStatus.NotFound, "Resource not found", "NOT_FOUND"));
        var result = await _controller.GetAsync(tariffResponse.Id);
        var notFoundObjectResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status404NotFound, notFoundObjectResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(notFoundObjectResult.Value);
        Assert.Equal("Resource not found", problem.Title);
        Assert.Equal("NOT_FOUND", problem.Code);
        _tariffService
            .Verify(service => service.GetByIdAsync(tariffResponse.Id), Times.Once);
    }

    [Fact]
    public async Task GetAsync_WhenServiceReturnsInvalidRequest_ReturnsBadRequest()
    {
        var tariffResponse = CreateTariffResponse();
        _tariffService
            .Setup(service => service.GetByIdAsync(tariffResponse.Id))
            .ReturnsAsync(CreateFailureResult(ResultStatus.InvalidRequest, "Bad request", "INVALID_REQUEST"));
        var result = await _controller.GetAsync(tariffResponse.Id);
        var badRequestObjectResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, badRequestObjectResult.StatusCode);
        var problem = Assert.IsType<ApiProblemDetails>(badRequestObjectResult.Value);
        Assert.Equal("Bad Request", problem.Title);
        Assert.Equal("INVALID_REQUEST", problem.Code);
        _tariffService
            .Verify(service => service.GetByIdAsync(tariffResponse.Id), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_WhenTariffsExist_ReturnsOk()
    {
        var request = new List<TariffResponse>
        {
            CreateTariffResponse(),
            CreateTariffResponse(),
        };
        _tariffService
            .Setup(x => x.GetAllTariffsAsync())
            .ReturnsAsync(request);
        var result = await _controller.GetAllAsync();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
        var response = Assert.IsType<List<TariffResponse>>(okResult.Value);
        Assert.Equal(2, response.Count);
        Assert.Equal(request[0].Id, response[0].Id);
        Assert.Equal(request[1].Id, response[1].Id);
        _tariffService
            .Verify(service => service.GetAllTariffsAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_WhenNoTariffsExist_ReturnsEmptyList()
    {
        var request = new List<TariffResponse>();
        _tariffService
            .Setup(x => x.GetAllTariffsAsync())
            .ReturnsAsync(request);
        var result = await _controller.GetAllAsync();
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
        var response = Assert.IsType<List<TariffResponse>>(okResult.Value);
        Assert.Empty(response);
        _tariffService
            .Verify(service => service.GetAllTariffsAsync(), Times.Once);
    }

    [Fact]
    public void CreateAsync_RequiresAdminRole()
    {
        var method = typeof(TariffController).GetMethod(nameof(TariffController.CreateAsync));
        Assert.NotNull(method);

        var authorize = method.GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(authorize);
        Assert.Equal(nameof(UserRole.Admin), authorize.Roles);
    }

    [Fact]
    public void GetAsync_AllowsAnonymousAccess()
    {
        var method = typeof(TariffController).GetMethod(nameof(TariffController.GetAsync));
        var attribute = method!.GetCustomAttribute<AllowAnonymousAttribute>();
        Assert.NotNull(attribute);
    }

    [Fact]
    public void GetAllAsync_AllowsAnonymousAccess()
    {
        var method = typeof(TariffController).GetMethod(nameof(TariffController.GetAllAsync));
        var attribute = method!.GetCustomAttribute<AllowAnonymousAttribute>();
        Assert.NotNull(attribute);
    }
}
