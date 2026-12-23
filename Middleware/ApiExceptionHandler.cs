using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace MinimalApi.Middleware;

internal sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not BadHttpRequestException badRequest ||
            badRequest.StatusCode is < StatusCodes.Status400BadRequest or >= StatusCodes.Status500InternalServerError)
        {
            return false;
        }

        logger.LogWarning(badRequest, "Rejected request with status code {StatusCode}.", badRequest.StatusCode);

        httpContext.Response.StatusCode = badRequest.StatusCode;
        httpContext.Response.ContentType = "application/problem+json";
        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = badRequest.StatusCode,
            Title = ReasonPhrases.GetReasonPhrase(badRequest.StatusCode),
            Detail = "The request could not be processed.",
            Instance = httpContext.Request.Path
        }, cancellationToken);

        return true;
    }
}
