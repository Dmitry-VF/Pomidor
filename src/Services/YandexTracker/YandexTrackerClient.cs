using System.Net.Http.Headers;
using System.Text.Json;
using Pomidor.Models.Api;

namespace Pomidor.Services.YandexTracker;

public class YandexTrackerClient : IYandexTrackerClient
{
    private readonly HttpClient _http;

    public YandexTrackerClient()
    {
        _http = new HttpClient { BaseAddress = new Uri("https://api.tracker.yandex.net") };
    }

    public void Configure(string token, string orgId, OrgIdType orgIdType)
    {
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("OAuth", token);
        _http.DefaultRequestHeaders.Remove("X-Org-ID");
        _http.DefaultRequestHeaders.Remove("X-Cloud-Org-ID");

        var headerName = orgIdType == OrgIdType.Cloud ? "X-Cloud-Org-ID" : "X-Org-ID";
        _http.DefaultRequestHeaders.Add(headerName, orgId);
    }

    public async Task<YandexUser> GetCurrentUserAsync()
    {
        var response = await _http.GetAsync("/v2/myself");
        if (!response.IsSuccessStatusCode)
            throw new TrackerApiException((int)response.StatusCode,
                $"Tracker API error: {response.StatusCode}");

        return JsonSerializer.Deserialize<YandexUser>(
            await response.Content.ReadAsStringAsync())
            ?? throw new TrackerApiException(0, "Empty response");
    }
}
