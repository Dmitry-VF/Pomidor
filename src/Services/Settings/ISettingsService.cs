namespace Pomidor.Services.Settings;

public interface ISettingsService
{
    Task<string?> GetAsync(string key);
    Task<T> GetAsync<T>(string key, T defaultValue);
    Task SetAsync(string key, string value);
}
