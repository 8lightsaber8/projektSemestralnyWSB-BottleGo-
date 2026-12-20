using Microsoft.AspNetCore.Mvc;

namespace KaucjaGoProjektSemestralny.Common.Results;

public class ApiProblemDetails : ProblemDetails
{
    public string Code { get; set; } = null!;

    public Dictionary<string, string[]>? Errors { get; set; }
}
