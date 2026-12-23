namespace MinimalApi.Models;

/// <summary>Bearer token returned after successful authentication.</summary>
public sealed record TokenResponse(string AccessToken, string TokenType, DateTimeOffset ExpiresAt);
