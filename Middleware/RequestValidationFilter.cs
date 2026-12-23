using System.ComponentModel.DataAnnotations;
using MinimalApi.Models;

namespace MinimalApi.Middleware;

internal sealed class RequestValidationFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var request = context.Arguments.FirstOrDefault(argument =>
            argument is CreateUserRequest or UpdateUserRequest or TokenRequest);

        if (request is not null)
        {
            var validationResults = new List<ValidationResult>();
            if (!Validator.TryValidateObject(
                    request,
                    new ValidationContext(request),
                    validationResults,
                    validateAllProperties: true))
            {
                return TypedResults.Json(
                    new ApiErrorResponse("Request validation failed."),
                    statusCode: StatusCodes.Status400BadRequest);
            }
        }

        return await next(context);
    }
}
