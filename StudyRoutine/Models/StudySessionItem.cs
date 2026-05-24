using SQLite;

namespace StudyRoutine.Models;

public class StudySessionItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Subject { get; set; } = string.Empty;

    public DateTime SessionDate { get; set; }

    public TimeSpan StartTime { get; set; }

    public TimeSpan EndTime { get; set; }

    public string Note { get; set; } = string.Empty;
}