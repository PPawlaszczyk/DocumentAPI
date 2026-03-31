using DocumentAPI.Application.Exceptions;
using DocumentAPI.Domain.Exceptions;
using DocumentAPI.Infrastructure.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace DocumentAPI.Api.Middleware;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var statusCode = exception switch
        {
            DocumentNotFoundException or DocumentItemNotFoundException or KeyNotFoundException => StatusCodes.Status404NotFound,
            DocumentDatabaseConcurrencyException or DocumentConcurrencyException => StatusCodes.Status409Conflict,
            DomainException or InvalidOperationException or ArgumentException => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception occurred.");
        }

        var code = exception switch
        {
            DomainException de => de.Code,
            AppException ae => ae.Code,
            InfrastructureException ie => ie.Code,
            _ => null
        };

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = code ?? (statusCode == 500 ? "Internal Server Error" : "An error occurred"),
            Detail = statusCode == 500 ? "An unexpected error occurred." : exception.Message
        };

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);

        return true;
    }
}
