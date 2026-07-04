namespace Pomidor.Services.OAuth;

public interface IOAuthService
{
    string GetAuthorizationUrl(string clientId);
    Task<string> ExchangeVerificationCodeAsync(string clientId, string clientSecret, string code);
    Task<string?> TryGetOrgIdAsync(string token);
}
