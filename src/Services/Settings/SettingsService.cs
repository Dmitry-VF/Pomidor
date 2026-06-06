using Pomidor.Models.Db;
using Pomidor.Services.Database;

namespace Pomidor.Services.Settings;

public class SettingsService(DatabaseService db) : ISettingsService
{
    public async Task<string?> GetAsync(string key)
    {
        var row = await db.Connection.FindAsync<Setting>(key);
        return row?.Value;
    }

    public async Task<T> GetAsync<T>(string key, T defaultValue)
    {
        var value = await GetAsync(key);
        if (value is null) return defaultValue;
        try { return (T)Convert.ChangeType(value, typeof(T)); }
        catch { return defaultValue; }
    }

    public async Task SetAsync(string key, string value)
    {
        await db.Connection.InsertOrReplaceAsync(new Setting { Key = key, Value = value });
    }
}
