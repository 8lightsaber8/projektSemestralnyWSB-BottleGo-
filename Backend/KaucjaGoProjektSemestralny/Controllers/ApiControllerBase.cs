using Microsoft.AspNetCore.Mvc;
using KaucjaGoProjektSemestralny.Common.Results;

namespace KaucjaGoProjektSemestralny.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected ObjectResult NotFoundProblem(string detail)
    {
        return NotFound(new ProblemDetails
        {
            Title = "Resource not found",
            Detail = detail,
            Status = StatusCodes.Status404NotFound
        });
    }

    protected ObjectResult ConflictProblem(string detail)
    {
        return Conflict(new ProblemDetails
        {
            Title = "Conflict",
            Detail = detail,
            Status = StatusCodes.Status409Conflict
        });
    }

    protected ObjectResult BadRequestProblem(string detail)
    {
        return BadRequest(new ProblemDetails
        {
            Title = "Bad Request",
            Detail = detail,
            Status = StatusCodes.Status400BadRequest
        });
    }

    protected ObjectResult ForbiddenProblem(string detail)
    {
        return StatusCode(
            StatusCodes.Status403Forbidden,
            new ProblemDetails
            {
                Title = "Forbidden",
                Detail = detail,
                Status = StatusCodes.Status403Forbidden
            });
    }

    protected ActionResult<T> HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
            return Ok(result.Value);

        return result.Status switch
        {
            ResultStatus.NotFound =>
                NotFoundProblem(result.Error!),

            ResultStatus.Forbidden =>
                ForbiddenProblem(result.Error!),

            ResultStatus.Conflict =>
                ConflictProblem(result.Error!),

            ResultStatus.InvalidRequest =>
                BadRequestProblem(result.Error!),

            _ => Problem(
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Internal Server Error")
        };
    }

}
