using SQLite;

namespace Pomidor.Models.Db;

[Table("WorkSessions")]
public class WorkSession
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    public string IssueKey { get; set; } = "";
    public string IssueTitle { get; set; } = "";
    public DateTime StartedAt { get; set; }
    public int DurationSeconds { get; set; }
    public bool LoggedToTracker { get; set; }
}
