using Microsoft.AspNetCore.Mvc;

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
            Title = "Conflict Problem",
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

}
