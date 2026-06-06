using SQLite;

namespace Pomidor.Models.Db;

[Table("Settings")]
public class Setting
{
    [PrimaryKey] public string Key { get; set; } = "";
    public string Value { get; set; } = "";
}
