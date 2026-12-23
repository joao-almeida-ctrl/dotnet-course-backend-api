using Microsoft.AspNetCore.Http.HttpResults;
using MinimalApi.Middleware;
using MinimalApi.Models;

public static class UserEndpoints
{
    public static WebApplication MapUserEndpoints(this WebApplication app)
    {
        app.MapGet("/users", (IUserService users) =>
                TypedResults.Ok(users.GetAll().Select(ToResponse).ToArray()))
            .WithName("GetUsers")
            .WithSummary("Get all users")
            .WithDescription("Returns all users currently stored by the API.")
            .Produces<UserResponse[]>()
            .Produces<ApiErrorResponse>(StatusCodes.Status401Unauthorized)
            .RequireAuthorization();

        app.MapGet("/users/{userId:guid}",
                Results<Ok<UserResponse>, NotFound> (Guid userId, IUserService users) =>
                users.GetById(userId) is { } user
                    ? TypedResults.Ok(ToResponse(user))
                    : TypedResults.NotFound())
            .WithName("GetUserById")
            .WithSummary("Get a user by ID")
            .WithDescription("Returns the user with the specified ID.")
            .Produces<UserResponse>()
            .Produces<ApiErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ApiErrorResponse>(StatusCodes.Status404NotFound)
            .RequireAuthorization();

        app.MapPost("/users", Results<Created<UserResponse>, Conflict> (CreateUserRequest request, IUserService users) =>
                {
                    var user = ToUser(request);
                    return users.TryCreate(user)
                        ? TypedResults.Created($"/users/{user.UserId}", ToResponse(user))
                        : TypedResults.Conflict();
                })
            .WithName("CreateUser")
            .WithSummary("Create a user")
            .WithDescription("Creates a user unless its ID is already in use.")
            .Produces<UserResponse>(StatusCodes.Status201Created)
            .Produces<ApiErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ApiErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ApiErrorResponse>(StatusCodes.Status409Conflict)
            .AddEndpointFilter<RequestValidationFilter>()
            .RequireAuthorization();

        app.MapPut("/users/{userId:guid}",
                Results<Ok<UserResponse>, NotFound, BadRequest> (Guid userId, UpdateUserRequest request, IUserService users) =>
                {
                    if (request.UserId != userId)
                    {
                        return TypedResults.BadRequest();
                    }

                    var user = ToUser(request);
                    return users.TryUpdate(userId, user)
                        ? TypedResults.Ok(ToResponse(user))
                        : TypedResults.NotFound();
                })
            .WithName("UpdateUser")
            .WithSummary("Update a user")
            .WithDescription("Replaces a user, provided the body ID matches the route ID.")
            .Produces<UserResponse>()
            .Produces<ApiErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ApiErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ApiErrorResponse>(StatusCodes.Status404NotFound)
            .AddEndpointFilter<RequestValidationFilter>()
            .RequireAuthorization();

        app.MapDelete("/users/{userId:guid}",
                Results<NoContent, NotFound> (Guid userId, IUserService users) =>
                    users.TryDelete(userId)
                        ? TypedResults.NoContent()
                        : TypedResults.NotFound())
            .WithName("DeleteUser")
            .WithSummary("Delete a user")
            .WithDescription("Deletes the user with the specified ID.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ApiErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ApiErrorResponse>(StatusCodes.Status404NotFound)
            .RequireAuthorization();

        return app;
    }

    private static User ToUser(CreateUserRequest request) =>
        new()
        {
            UserId = request.UserId,
            UserName = request.UserName,
            UserAge = request.UserAge,
            Email = request.Email
        };

    private static User ToUser(UpdateUserRequest request) =>
        new()
        {
            UserId = request.UserId,
            UserName = request.UserName,
            UserAge = request.UserAge,
            Email = request.Email
        };

    private static UserResponse ToResponse(User user) =>
        new(user.UserId, user.UserName, user.UserAge, user.Email);
}
