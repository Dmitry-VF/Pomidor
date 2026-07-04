using Pomidor.Models.Db;
using SQLite;

namespace Pomidor.Services.Database;

public class DatabaseService
{
    private readonly string _path;
    private readonly SQLiteAsyncConnection _db;

    public DatabaseService()
    {
        _path = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Pomidor", "pomidor.db");
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        _db = new SQLiteAsyncConnection(_path);
    }

    // Синхронная инициализация для вызова при старте приложения (до event loop)
    public void Initialize()
    {
        using var sync = new SQLiteConnection(_path);
        sync.CreateTable<WorkSession>();
        sync.CreateTable<Setting>();
    }

    public SQLiteAsyncConnection Connection => _db;

    public string? GetSettingSync(string key)
    {
        using var sync = new SQLiteConnection(_path);
        return sync.Find<Setting>(key)?.Value;
    }
}
