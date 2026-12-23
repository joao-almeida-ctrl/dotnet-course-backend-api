using System.ComponentModel.DataAnnotations;

namespace MinimalApi.Models;

/// <summary>Credentials for the local development login endpoint.</summary>
public sealed record TokenRequest
{
    [Required, EmailAddress, StringLength(254)]
    public required string Email { get; init; }

    [Required, StringLength(256, MinimumLength = 1)]
    public required string Password { get; init; }
}
