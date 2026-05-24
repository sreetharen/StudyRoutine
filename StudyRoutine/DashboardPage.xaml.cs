using StudyRoutine.Data;
using StudyRoutine.Models;

namespace StudyRoutine;

public partial class DashboardPage : ContentPage
{
    private readonly TaskDatabase _database;

    public DashboardPage(TaskDatabase database)
    {
        InitializeComponent();
        _database = database;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Reset progress bar to 0 before loading data so the animation plays every time you view the page
        WeeklyProgressBar.Progress = 0;

        await LoadDashboardDataAsync();
    }

    private async Task LoadDashboardDataAsync()
    {
        DateTime today = DateTime.Today;

        // Monday start
        int diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
        DateTime weekStart = today.AddDays(-diff).Date;

        // Sunday end
        DateTime weekEnd = weekStart.AddDays(6).Date.AddHours(23).AddMinutes(59).AddSeconds(59);

        var weeklyTasks = await _database.GetTasksDueBetweenAsync(weekStart, weekEnd);
        var weeklySessions = await _database.GetSessionsBetweenAsync(weekStart, weekEnd);
        var weeklyFocusSessions = await _database.GetFocusSessionsBetweenAsync(weekStart, weekEnd);

        int totalTasks = weeklyTasks.Count;
        int completedTasks = weeklyTasks.Count(t => t.IsCompleted);

        double progress = totalTasks > 0
            ? (double)completedTasks / totalTasks
            : 0;

        // FIX 1: Smart Human-Readable Time formatting instead of decimals
        int totalFocusMinutes = weeklyFocusSessions.Sum(f => f.DurationMinutes);
        int hours = totalFocusMinutes / 60;
        int minutes = totalFocusMinutes % 60;

        if (hours > 0 && minutes > 0)
            FocusHoursLabel.Text = $"{hours}h {minutes}m";
        else if (hours > 0)
            FocusHoursLabel.Text = $"{hours}h";
        else
            FocusHoursLabel.Text = $"{minutes}m";

        // Planner sync fix
        int plannedSessions = weeklySessions.Count(s => s.SessionDate.Date >= DateTime.Today);

        // Update the text labels instantly
        ProgressPercentLabel.Text = $"{progress:P0}";
        CompletedTasksLabel.Text = completedTasks.ToString();
        PlannedSessionsLabel.Text = $"{plannedSessions} sessions this week";

        // EXPERT POLISH: Smoothly animate the progress bar filling up over 750 milliseconds
        await WeeklyProgressBar.ProgressTo(progress, 750, Easing.CubicOut);
    }

    private async void OnAboutClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AboutPage));
    }
}