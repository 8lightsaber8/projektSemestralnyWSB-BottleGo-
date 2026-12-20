using System.ComponentModel.DataAnnotations;
using KaucjaGoProjektSemestralny.Exceptions;
using KaucjaGoProjektSemestralny.Common.Results;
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
                throw;

            _logger.LogError(
                ex,
                "An unhandled exception occurred.");

            var (statusCode, code, title) = ex switch
            {
                NotFoundException =>
                    (StatusCodes.Status404NotFound,
                        "RESOURCE_NOT_FOUND", "Resource not found"),

                CourierRoleException =>
                    (StatusCodes.Status403Forbidden,
                        "COURIER_ROLE_FORBIDDEN", "Forbidden"),

                EmailAlreadyExistsException =>
                    (StatusCodes.Status409Conflict,
                        "USER_EMAIL_ALREADY_EXISTS", "Conflict"),

                ForbiddenException =>
                    (StatusCodes.Status403Forbidden,
                        "ACCESS_FORBIDDEN", "Forbidden"),

                WrongCourierException =>
                    (StatusCodes.Status403Forbidden,
                        "ORDER_WRONG_COURIER", "Forbidden"),

                InvalidCredentialsException =>
                    (StatusCodes.Status401Unauthorized,
                        "INVALID_CREDENTIALS", "Unauthorized"),

                OrderConflictException =>
                    (StatusCodes.Status409Conflict,
                        "ORDER_CONFLICT", "Conflict"),

                ValidationException =>
                    (StatusCodes.Status400BadRequest,
                        "VALIDATION_ERROR", "Validation failed"),

                ArgumentException =>
                    (StatusCodes.Status400BadRequest,
                        "INVALID_ARGUMENT", "Bad request"),

                _ =>
                    (StatusCodes.Status500InternalServerError,
                        "INTERNAL_SERVER_ERROR", "Internal Server Error")
            };

            var problem = new ApiProblemDetails
            {
                Title = title,
                Status = statusCode,
                Code = code,
                Detail = statusCode == StatusCodes.Status500InternalServerError
                    ? "An unexpected error occurred."
                    : ex.Message,
                Instance = context.Request.Path
            };

            context.Response.StatusCode = statusCode;

            await context.Response.WriteAsJsonAsync(problem);
        }
    }
}
