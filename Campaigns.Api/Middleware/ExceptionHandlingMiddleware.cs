using Campaigns.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Campaigns.Api.Middleware;

// Reserved for centralized exception mapping if the API grows.
// Controller/service exceptions are currently handled by the Problem Details filter below.
public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try { await next(context); }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled request error");
            var (status, title) = ex switch
            {
                KeyNotFoundException => (StatusCodes.Status404NotFound, "No trobat"),
                DomainException => (StatusCodes.Status409Conflict, "Regla de negoci no complerta"),
                _ => (StatusCodes.Status500InternalServerError, "Error intern")
            };
            context.Response.StatusCode = status;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = status, Title = title, Detail = ex.Message,
                Instance = context.Request.Path
            });
        }
    }
}
