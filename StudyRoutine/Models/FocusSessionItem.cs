using SQLite;

namespace StudyRoutine.Models;

public class FocusSessionItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Subject { get; set; } = string.Empty;

    public int DurationMinutes { get; set; }

    public DateTime CompletedAt { get; set; }
}