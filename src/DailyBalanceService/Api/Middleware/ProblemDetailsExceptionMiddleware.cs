using System.Net;
using Microsoft.AspNetCore.Mvc;

namespace DailyBalanceService.Api.Middleware;

public sealed class ProblemDetailsExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IHostEnvironment _env;

    public ProblemDetailsExceptionMiddleware(RequestDelegate next, IHostEnvironment env)
    {
        _next = next;
        _env = env;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await WriteProblemDetails(context, ex);
        }
    }

    private async Task WriteProblemDetails(HttpContext context, Exception ex)
    {
        var status = ex switch
        {
            ConflictException => StatusCodes.Status409Conflict,
            ValidationException => StatusCodes.Status400BadRequest,
            NotFoundException => StatusCodes.Status404NotFound,
            _ => StatusCodes.Status500InternalServerError
        };

        var problem = new ProblemDetails
        {
            Type = $"https://httpstatuses.com/{status}",
            Title = status switch
            {
                StatusCodes.Status400BadRequest => "Requisição inválida",
                StatusCodes.Status404NotFound => "Recurso não encontrado",
                StatusCodes.Status409Conflict => "Conflito",
                _ => "Erro interno"
            },
            Status = status,
            Detail = status == StatusCodes.Status500InternalServerError && !_env.IsDevelopment()
                ? "Ocorreu um erro inesperado."
                : ex.Message,
            Instance = context.Request.Path
        };

        problem.Extensions["traceId"] = context.TraceIdentifier;

        if (_env.IsDevelopment())
            problem.Extensions["exceptionType"] = ex.GetType().FullName;

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = status;

        await context.Response.WriteAsJsonAsync(problem);
    }
}

public sealed class ValidationException : Exception
{
    public ValidationException(string message) : base(message) { }
}

public sealed class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

public sealed class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}
