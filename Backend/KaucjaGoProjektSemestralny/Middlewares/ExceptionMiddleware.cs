using System.ComponentModel.DataAnnotations;
using KaucjaGoProjektSemestralny.Exceptions;
using KaucjaGoProjektSemestralny.Attributes;
using Microsoft.AspNetCore.Mvc;

namespace KaucjaGoProjektSemestralny.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            if (context.Response.HasStarted)
            {
                throw;
            }

            _logger.LogError(ex, "An unhandled exception occurred.");
            var statusCode = StatusCodes.Status500InternalServerError;
            switch (ex)
            {
                case NotFoundException:
                    statusCode = StatusCodes.Status404NotFound;
                    break;
                case CourierRoleException:
                    statusCode = StatusCodes.Status403Forbidden;
                    break;
                case EmailAlreadyExistsException:
                    statusCode = StatusCodes.Status409Conflict;
                    break;
                case ForbiddenException:
                    statusCode = StatusCodes.Status403Forbidden;
                    break;
                case WrongCourierException:
                    statusCode = StatusCodes.Status403Forbidden;
                    break;
                case InvalidCredentialsException:
                    statusCode = StatusCodes.Status401Unauthorized;
                    break;
                case OrderConflictException:
                    statusCode = StatusCodes.Status409Conflict;
                    break;
                case ArgumentException:
                    statusCode = StatusCodes.Status400BadRequest;
                    break;
                case ValidationException:
                    statusCode = StatusCodes.Status400BadRequest;
                    break;
                default:
                    statusCode = StatusCodes.Status500InternalServerError;
                    break;
            }

            context.Response.StatusCode = statusCode;
            var problem = new ProblemDetails
            {
                Title = "Request error",
                Status = statusCode,
                Detail = statusCode == StatusCodes.Status500InternalServerError
                    ? "An unexpected error occurred."
                    : ex.Message,
                Instance = context.Request.Path
            };
            await context.Response.WriteAsJsonAsync(problem);
        }
    }
}
