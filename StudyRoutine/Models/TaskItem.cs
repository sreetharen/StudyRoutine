using SQLite;

namespace StudyRoutine.Models;

public class TaskItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Title { get; set; } = string.Empty;

    [NotNull]
    public string Subject { get; set; } = string.Empty;

    public DateTime DueDate { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? CompletedAt { get; set; }

    // NEW: Smart property that automatically calculates if it is late.
    // Only returns true if the date has passed AND it is not finished yet.
    [Ignore]
    public bool IsOverdue => DueDate.Date < DateTime.Today && !IsCompleted;
}