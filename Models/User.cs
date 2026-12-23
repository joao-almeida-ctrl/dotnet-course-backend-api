namespace MinimalApi.Models;

/// <summary>Represents a user stored by the API.</summary>
public sealed class User
{
    public required Guid UserId { get; init; }

    public required string UserName { get; init; }

    public required int UserAge { get; init; }

    public required string Email { get; init; }
}
