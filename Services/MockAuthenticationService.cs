using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using MinimalApi.Models;

namespace MinimalApi.Services;

public sealed class MockAuthenticationService : IMockAuthenticationService
{
    private static readonly TimeSpan TokenLifetime = TimeSpan.FromMinutes(30);
    private readonly string _email;
    private readonly byte[] _passwordHash;
    private readonly string _issuer;
    private readonly string _audience;
    private readonly SigningCredentials _signingCredentials;

    public MockAuthenticationService(
        string email,
        string password,
        string issuer,
        string audience,
        byte[] signingKey)
    {
        _email = email.Trim();
        _passwordHash = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        _issuer = issuer;
        _audience = audience;
        _signingCredentials = new SigningCredentials(
            new SymmetricSecurityKey(signingKey),
            SecurityAlgorithms.HmacSha256);
    }

    public TokenResponse? Authenticate(TokenRequest request)
    {
        var suppliedPasswordHash = SHA256.HashData(Encoding.UTF8.GetBytes(request.Password));
        var emailMatches = string.Equals(request.Email.Trim(), _email, StringComparison.OrdinalIgnoreCase);
        var passwordMatches = CryptographicOperations.FixedTimeEquals(_passwordHash, suppliedPasswordHash);

        if (!(emailMatches & passwordMatches))
        {
            return null;
        }

        var issuedAt = DateTimeOffset.UtcNow;
        var expiresAt = issuedAt.Add(TokenLifetime);
        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims:
            [
                new Claim(JwtRegisteredClaimNames.Sub, _email),
                new Claim(JwtRegisteredClaimNames.Email, _email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            ],
            notBefore: issuedAt.UtcDateTime,
            expires: expiresAt.UtcDateTime,
            signingCredentials: _signingCredentials);

        return new TokenResponse(
            new JwtSecurityTokenHandler().WriteToken(token),
            "Bearer",
            expiresAt);
    }
}
