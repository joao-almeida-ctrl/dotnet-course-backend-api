using System.ComponentModel.DataAnnotations;

namespace MinimalApi.Models;

/// <summary>Payload for creating a user.</summary>
public sealed record CreateUserRequest
{
    [NotEmptyGuid]
    public required Guid UserId { get; init; }

    [Required, StringLength(100)]
    public required string UserName { get; init; }

    [Range(0, 150)]
    public required int UserAge { get; init; }

    [Required, EmailAddress, StringLength(254)]
    public required string Email { get; init; }
}

/// <summary>Payload for updating a user.</summary>
public sealed record UpdateUserRequest
{
    [NotEmptyGuid]
    public required Guid UserId { get; init; }

    [Required, StringLength(100)]
    public required string UserName { get; init; }

    [Range(0, 150)]
    public required int UserAge { get; init; }

    [Required, EmailAddress, StringLength(254)]
    public required string Email { get; init; }
}

/// <summary>Represents a user returned by the API.</summary>
public sealed record UserResponse(Guid UserId, string UserName, int UserAge, string Email);

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
internal sealed class NotEmptyGuidAttribute : ValidationAttribute
{
    public NotEmptyGuidAttribute()
        : base("The user ID must not be empty.")
    {
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext) =>
        value is Guid userId && userId != Guid.Empty
            ? ValidationResult.Success
            : new ValidationResult(ErrorMessage);
}
