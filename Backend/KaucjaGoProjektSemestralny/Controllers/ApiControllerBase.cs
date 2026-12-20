using Microsoft.AspNetCore.Mvc;
using KaucjaGoProjektSemestralny.Common.Results;

namespace KaucjaGoProjektSemestralny.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected ObjectResult NotFoundProblem(string detail, string code)
    {
        return NotFound(new ApiProblemDetails
        {
            Title = "Resource not found",
            Detail = detail,
            Status = StatusCodes.Status404NotFound,
            Code = code
        });
    }

    protected ObjectResult ConflictProblem(string detail, string code)
    {
        return Conflict(new ApiProblemDetails
        {
            Title = "Conflict",
            Detail = detail,
            Status = StatusCodes.Status409Conflict,
            Code = code
        });
    }

    protected ObjectResult BadRequestProblem(string detail, string code)
    {
        return BadRequest(new ApiProblemDetails
        {
            Title = "Bad Request",
            Detail = detail,
            Status = StatusCodes.Status400BadRequest,
            Code = code
        });
    }

    protected ObjectResult ForbiddenProblem(string detail, string code)
    {
        return StatusCode(StatusCodes.Status403Forbidden, new ApiProblemDetails
        {
            Title = "Forbidden",
            Detail = detail,
            Status = StatusCodes.Status403Forbidden,
            Code = code
        });
    }

    protected ActionResult<T> HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
            return Ok(result.Value);

        return result.Status switch
        {
            ResultStatus.NotFound =>
                NotFoundProblem(result.Error!, result.Code!),

            ResultStatus.Forbidden =>
                ForbiddenProblem(result.Error!, result.Code!),

            ResultStatus.Conflict =>
                ConflictProblem(result.Error!, result.Code!),

            ResultStatus.InvalidRequest =>
                BadRequestProblem(result.Error!, result.Code!),

            _ => Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Internal Server Error")
        };
    }
}
