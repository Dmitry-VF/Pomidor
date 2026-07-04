using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Pomidor.Models.Api;

namespace Pomidor.Services.OAuth;

public class YandexOAuthService : IOAuthService
{
    private const string RedirectUri = "https://oauth.yandex.ru/verification_code";

    public string GetAuthorizationUrl(string clientId) =>
        "https://oauth.yandex.com/authorize" +
        $"?response_type=code" +
        $"&client_id={Uri.EscapeDataString(clientId)}" +
        $"&redirect_uri={Uri.EscapeDataString(RedirectUri)}";

    public void OpenBrowser(string clientId) =>
        Process.Start(new ProcessStartInfo(GetAuthorizationUrl(clientId)) { UseShellExecute = true });

    public async Task<string> ExchangeVerificationCodeAsync(
        string clientId, string clientSecret, string code)
    {
        using var http = new HttpClient();
        var content = new FormUrlEncodedContent([
            new KeyValuePair<string, string>("grant_type",    "authorization_code"),
            new KeyValuePair<string, string>("code",          code.Trim()),
            new KeyValuePair<string, string>("client_id",     clientId),
            new KeyValuePair<string, string>("client_secret", clientSecret),
            new KeyValuePair<string, string>("redirect_uri",  RedirectUri),
        ]);

        var response = await http.PostAsync("https://oauth.yandex.com/token", content);
        var json     = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new OAuthException($"Ошибка обмена кода на токен ({(int)response.StatusCode}).");

        var token = JsonSerializer.Deserialize<TokenResponse>(json)
            ?? throw new OAuthException("Пустой ответ сервера.");

        if (string.IsNullOrEmpty(token.AccessToken))
            throw new OAuthException("Токен не получен.");

        return token.AccessToken;
    }

    public async Task<string?> TryGetOrgIdAsync(string oauthToken)
    {
        return await TryGet360OrgIdAsync(oauthToken)
            ?? await TryGetCloudOrgIdAsync(oauthToken);
    }

    private static async Task<string?> TryGet360OrgIdAsync(string oauthToken)
    {
        try
        {
            using var http = new HttpClient();
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("OAuth", oauthToken);
            var response = await http.GetAsync("https://api360.yandex.net/directory/v1/org/");
            if (!response.IsSuccessStatusCode) return null;

            var data = JsonSerializer.Deserialize<YandexOrgListResponse>(
                await response.Content.ReadAsStringAsync());
            var id = data?.Organizations?.FirstOrDefault()?.Id;
            return id > 0 ? id.ToString() : null;
        }
        catch { return null; }
    }

    private static async Task<string?> TryGetCloudOrgIdAsync(string oauthToken)
    {
        try
        {
            using var http = new HttpClient();

            var iamResp = await http.PostAsJsonAsync(
                "https://iam.api.cloud.yandex.net/iam/v1/tokens",
                new { yandexPassportOauthToken = oauthToken });
            if (!iamResp.IsSuccessStatusCode) return null;

            var iam = JsonSerializer.Deserialize<IamTokenResponse>(
                await iamResp.Content.ReadAsStringAsync());
            if (string.IsNullOrEmpty(iam?.IamToken)) return null;

            http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", iam.IamToken);
            var orgResp = await http.GetAsync(
                "https://organization-manager.api.cloud.yandex.net/organization-manager/v1/organizations");
            if (!orgResp.IsSuccessStatusCode) return null;

            var orgs = JsonSerializer.Deserialize<CloudOrgListResponse>(
                await orgResp.Content.ReadAsStringAsync());
            var id = orgs?.Organizations?.FirstOrDefault()?.Id;
            return string.IsNullOrEmpty(id) ? null : id;
        }
        catch { return null; }
    }
}
