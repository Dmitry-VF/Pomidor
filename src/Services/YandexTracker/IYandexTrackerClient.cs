using Pomidor.Models.Api;

namespace Pomidor.Services.YandexTracker;

public interface IYandexTrackerClient
{
    void Configure(string token, string orgId, OrgIdType orgIdType);
    Task<YandexUser> GetCurrentUserAsync();
}
