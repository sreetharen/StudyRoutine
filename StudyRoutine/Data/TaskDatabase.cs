using SQLite;
using StudyRoutine.Models;
using System.Diagnostics; // Added for error logging

namespace StudyRoutine.Data;

public class TaskDatabase
{
    private SQLiteAsyncConnection? _database;

    private async Task Init()
    {
        if (_database is not null)
            return;

        try
        {
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "studyroutine.db3");
            _database = new SQLiteAsyncConnection(dbPath);

            // Create tables
            await _database.CreateTableAsync<TaskItem>();
            await _database.CreateTableAsync<StudySessionItem>();
            await _database.CreateTableAsync<FocusSessionItem>();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Database Init Error] {ex.Message}");
        }
    }

    // =========================
    // TASK METHODS
    // =========================

    public async Task<List<TaskItem>> GetTasksAsync()
    {
        try
        {
            await Init();
            return await _database!.Table<TaskItem>()
                .OrderBy(t => t.DueDate)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[GetTasksAsync Error] {ex.Message}");
            return new List<TaskItem>();
        }
    }

    public async Task<int> SaveTaskAsync(TaskItem task)
    {
        try
        {
            await Init();

            if (task.Id != 0)
                return await _database!.UpdateAsync(task);

            return await _database!.InsertAsync(task);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[SaveTaskAsync Error] {ex.Message}");
            return 0;
        }
    }

    public async Task<int> DeleteTaskAsync(TaskItem task)
    {
        try
        {
            await Init();
            return await _database!.DeleteAsync(task);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[DeleteTaskAsync Error] {ex.Message}");
            return 0;
        }
    }

    // =========================
    // STUDY SESSION METHODS
    // =========================

    public async Task<List<StudySessionItem>> GetSessionsAsync()
    {
        try
        {
            await Init();
            return await _database!.Table<StudySessionItem>()
                .OrderBy(s => s.SessionDate)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[GetSessionsAsync Error] {ex.Message}");
            return new List<StudySessionItem>();
        }
    }

    public async Task<int> SaveSessionAsync(StudySessionItem session)
    {
        try
        {
            await Init();

            if (session.Id != 0)
                return await _database!.UpdateAsync(session);

            return await _database!.InsertAsync(session);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[SaveSessionAsync Error] {ex.Message}");
            return 0;
        }
    }

    public async Task<int> DeleteSessionAsync(StudySessionItem session)
    {
        try
        {
            await Init();
            return await _database!.DeleteAsync(session);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[DeleteSessionAsync Error] {ex.Message}");
            return 0;
        }
    }

    // =========================
    // FOCUS TIMER METHODS
    // =========================

    public async Task<List<FocusSessionItem>> GetFocusSessionsAsync()
    {
        try
        {
            await Init();
            return await _database!.Table<FocusSessionItem>()
                .OrderByDescending(f => f.CompletedAt)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[GetFocusSessionsAsync Error] {ex.Message}");
            return new List<FocusSessionItem>();
        }
    }

    public async Task<int> SaveFocusSessionAsync(FocusSessionItem session)
    {
        try
        {
            await Init();

            if (session.Id != 0)
                return await _database!.UpdateAsync(session);

            return await _database!.InsertAsync(session);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[SaveFocusSessionAsync Error] {ex.Message}");
            return 0;
        }
    }

    public async Task<int> DeleteFocusSessionAsync(FocusSessionItem session)
    {
        try
        {
            await Init();
            return await _database!.DeleteAsync(session);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[DeleteFocusSessionAsync Error] {ex.Message}");
            return 0;
        }
    }

    public async Task<List<TaskItem>> GetTasksDueBetweenAsync(DateTime startDate, DateTime endDate)
    {
        try
        {
            await Init();
            return await _database!.Table<TaskItem>()
                .Where(t => t.DueDate >= startDate && t.DueDate <= endDate)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[GetTasksDueBetweenAsync Error] {ex.Message}");
            return new List<TaskItem>();
        }
    }

    public async Task<List<StudySessionItem>> GetSessionsBetweenAsync(DateTime startDate, DateTime endDate)
    {
        try
        {
            await Init();
            return await _database!.Table<StudySessionItem>()
                .Where(s => s.SessionDate >= startDate && s.SessionDate <= endDate)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[GetSessionsBetweenAsync Error] {ex.Message}");
            return new List<StudySessionItem>();
        }
    }

    public async Task<List<FocusSessionItem>> GetFocusSessionsBetweenAsync(DateTime startDate, DateTime endDate)
    {
        try
        {
            await Init();
            return await _database!.Table<FocusSessionItem>()
                .Where(f => f.CompletedAt >= startDate && f.CompletedAt <= endDate)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[GetFocusSessionsBetweenAsync Error] {ex.Message}");
            return new List<FocusSessionItem>();
        }
    }
}