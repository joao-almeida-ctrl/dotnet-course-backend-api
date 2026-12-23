using MinimalApi.Models;

namespace MinimalApi.Services;

public interface IMockAuthenticationService
{
    TokenResponse? Authenticate(TokenRequest request);
}
