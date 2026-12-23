using Microsoft.AspNetCore.Http.HttpResults;
using MinimalApi.Middleware;
using MinimalApi.Models;
using MinimalApi.Services;

public static class AuthEndpoints
{
    public static WebApplication MapAuthEndpoints(this WebApplication app)
    {
        app.MapPost("/auth/token",
                Results<Ok<TokenResponse>, UnauthorizedHttpResult> (
                    TokenRequest request,
                    IMockAuthenticationService authentication) =>
                {
                    var token = authentication.Authenticate(request);
                    return token is null
                        ? TypedResults.Unauthorized()
                        : TypedResults.Ok(token);
                })
            .WithName("CreateDevelopmentToken")
            .WithSummary("Authenticate a local mock user")
            .WithDescription("Issues a short-lived bearer token for the configured development-only mock user.")
            .Produces<TokenResponse>()
            .Produces<ApiErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ApiErrorResponse>(StatusCodes.Status401Unauthorized)
            .AddEndpointFilter<RequestValidationFilter>();

        return app;
    }
}
