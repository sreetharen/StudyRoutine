using System.Collections.ObjectModel;
using StudyRoutine.Data;
using StudyRoutine.Models;
using Plugin.LocalNotification; // NEW: The Notification Engine

namespace StudyRoutine;

public partial class StudyPlannerPage : ContentPage
{
    private readonly TaskDatabase _database;
    private readonly ObservableCollection<StudySessionItem> _sessions = new();

    public StudyPlannerPage(TaskDatabase database)
    {
        InitializeComponent();

        _database = database;
        SessionCollectionView.ItemsSource = _sessions;

        // Lock the calendar so users cannot select past dates
        SessionDatePicker.MinimumDate = DateTime.Today;

        SessionDatePicker.Date = DateTime.Today;
        StartTimePicker.Time = new TimeSpan(18, 0, 0);
        EndTimePicker.Time = new TimeSpan(19, 0, 0);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadSessionsAsync();
    }

    private async Task LoadSessionsAsync()
    {
        // Fetch data BEFORE clearing to stop the flashing empty state
        var sessionsFromDb = await _database.GetSessionsAsync();
        var now = DateTime.Now;

        // THE SELF-CLEANING FILTER: 
        // Only keep sessions where the date is in the future OR (if it's today) the end time hasn't passed yet.
        // Also sorts them perfectly by Date and then Start Time!
        var upcomingSessions = sessionsFromDb
            .Where(s => s.SessionDate.Date > now.Date ||
                       (s.SessionDate.Date == now.Date && s.EndTime > now.TimeOfDay))
            .OrderBy(s => s.SessionDate)
            .ThenBy(s => s.StartTime)
            .ToList();

        // NOW clear the old UI list and populate the clean, sorted data
        _sessions.Clear();
        foreach (var session in upcomingSessions)
        {
            _sessions.Add(session);
        }
    }

    private async void OnAddSessionClicked(object sender, EventArgs e)
    {
        string subject = SubjectEntry.Text?.Trim() ?? string.Empty;
        DateTime sessionDate = SessionDatePicker.Date;
        TimeSpan startTime = StartTimePicker.Time;
        TimeSpan endTime = EndTimePicker.Time;
        string note = NoteEditor.Text?.Trim() ?? string.Empty;

        // 1. Check if subject is empty
        if (string.IsNullOrWhiteSpace(subject))
        {
            await DisplayAlert("Validation Error", "Subject is required.", "OK");
            return;
        }

        // 2. Check for negative time duration
        if (endTime <= startTime)
        {
            await DisplayAlert("Validation Error", "End time must be later than start time.", "OK");
            return;
        }

        // 3. Check for "Earlier Today" time travel
        if (sessionDate.Date == DateTime.Today && startTime < DateTime.Now.TimeOfDay)
        {
            await DisplayAlert("Validation Error", "You cannot schedule a study session for a time that has already passed today.", "OK");
            return;
        }

        // 4. Check for Overlapping Sessions (Double-Booking)
        bool isOverlapping = _sessions.Any(s =>
            s.SessionDate.Date == sessionDate.Date &&
            startTime < s.EndTime &&
            endTime > s.StartTime);

        if (isOverlapping)
        {
            await DisplayAlert("Schedule Conflict", "This time slot overlaps with an existing study session. Please choose a different time.", "OK");
            return;
        }

        var newSession = new StudySessionItem
        {
            Subject = subject,
            SessionDate = sessionDate,
            StartTime = startTime,
            EndTime = endTime,
            Note = note
        };

        await _database.SaveSessionAsync(newSession);

        // --- THE AUTOMATED NUDGE (NOTIFICATION LOGIC) ---
        // Combine Date and Time to find the exact start moment, then subtract 10 minutes
        DateTime exactStartTime = sessionDate + startTime;
        DateTime notificationTime = exactStartTime.AddMinutes(-10);

        // Only schedule the notification if the 10-minute warning hasn't already passed!
        // (e.g., if it's 2:00 PM and they schedule a session for 2:05 PM, we skip the reminder)
        if (notificationTime > DateTime.Now)
        {
            var request = new NotificationRequest
            {
                NotificationId = new Random().Next(100000, 999999), // Unique ID to prevent overwriting
                Title = "☕ Time to Focus",
                Description = $"Your study session for {subject} starts in 10 minutes.",
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = notificationTime
                }
            };

            if (await LocalNotificationCenter.Current.AreNotificationsEnabled() == false)
            {
                await LocalNotificationCenter.Current.RequestNotificationPermission();
            }

            await LocalNotificationCenter.Current.Show(request);
        }
        // ------------------------------------------------

        // Refresh the UI silently
        await LoadSessionsAsync();

        // Clear the form
        SubjectEntry.Text = string.Empty;
        SessionDatePicker.Date = DateTime.Today;
        StartTimePicker.Time = new TimeSpan(18, 0, 0);
        EndTimePicker.Time = new TimeSpan(19, 0, 0);
        NoteEditor.Text = string.Empty;

        // SUCCESS CONFIRMATION
        await DisplayAlert("Success", $"Your {subject} study session is scheduled.", "OK");
    }

    private async void OnDeleteSessionClicked(object sender, EventArgs e)
    {
        if (sender is SwipeItem swipeItem && swipeItem.CommandParameter is StudySessionItem session)
        {
            bool confirm = await DisplayAlert("Delete Session", $"Are you sure you want to delete the '{session.Subject}' study session?", "Yes", "No");

            if (confirm)
            {
                await _database.DeleteSessionAsync(session);
                await LoadSessionsAsync();
            }
        }
    }
}