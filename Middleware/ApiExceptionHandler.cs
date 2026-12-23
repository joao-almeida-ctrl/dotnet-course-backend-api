using Microsoft.AspNetCore.Diagnostics;

namespace MinimalApi.Middleware;

internal sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var statusCode = exception is BadHttpRequestException badRequest &&
                         badRequest.StatusCode is >= StatusCodes.Status400BadRequest and < StatusCodes.Status500InternalServerError
            ? badRequest.StatusCode
            : StatusCodes.Status500InternalServerError;

        var error = ApiErrorResponse.MessageForStatusCode(statusCode);
        if (statusCode < StatusCodes.Status500InternalServerError)
        {
            logger.LogWarning(
                "HTTP {Method} {Path} responded with {StatusCode} after an invalid request.",
                httpContext.Request.Method,
                httpContext.Request.Path,
                statusCode);
        }
        else
        {
            logger.LogError(
                exception,
                "HTTP {Method} {Path} responded with {StatusCode}.",
                httpContext.Request.Method,
                httpContext.Request.Path,
                statusCode);
        }

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(new ApiErrorResponse(error), cancellationToken);
        return true;
    }
}
