using System.Collections.ObjectModel;
using StudyRoutine.Data;
using StudyRoutine.Models;
using Plugin.LocalNotification; // NEW: The Notification Engine

namespace StudyRoutine;

public partial class TaskPage : ContentPage
{
    private readonly TaskDatabase _taskDatabase;
    private readonly ObservableCollection<TaskItem> _tasks = new();

    public TaskPage(TaskDatabase taskDatabase)
    {
        InitializeComponent();
        _taskDatabase = taskDatabase;

        TaskCollectionView.ItemsSource = _tasks;

        DueDatePicker.MinimumDate = DateTime.Today;
        DueDatePicker.Date = DateTime.Today;

        // Default the Time to 11:59 PM (Standard assignment deadline)
        DueTimePicker.Time = new TimeSpan(23, 59, 0);

        // Default the dropdown to "1 day before"
        ReminderPicker.SelectedIndex = 2;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadTasksAsync();
    }

    private async Task LoadTasksAsync()
    {
        var tasksFromDb = await _taskDatabase.GetTasksAsync();

        _tasks.Clear();
        foreach (var task in tasksFromDb)
        {
            _tasks.Add(task);
        }
    }

    private async void OnAddTaskClicked(object sender, EventArgs e)
    {
        string title = TitleEntry.Text?.Trim() ?? string.Empty;
        string subject = SubjectEntry.Text?.Trim() ?? string.Empty;

        // NEW: Combine Date and Time into one exact moment
        DateTime selectedDate = DueDatePicker.Date;
        TimeSpan selectedTime = DueTimePicker.Time;
        DateTime finalDueDate = selectedDate + selectedTime;

        if (string.IsNullOrWhiteSpace(title))
        {
            await DisplayAlert("Validation Error", "Task title is required.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(subject))
        {
            await DisplayAlert("Validation Error", "Subject is required.", "OK");
            return;
        }

        // NEW: Time Travel Validation
        if (finalDueDate <= DateTime.Now)
        {
            await DisplayAlert("Validation Error", "The due date and time must be in the future.", "OK");
            return;
        }

        var newTask = new TaskItem
        {
            Title = title,
            Subject = subject,
            DueDate = finalDueDate, // Use the combined date/time
            IsCompleted = false,
            CreatedAt = DateTime.Now
        };

        await _taskDatabase.SaveTaskAsync(newTask);

        // --- THE NOTIFICATION ENGINE ---
        DateTime? notificationTime = null;

        // Calculate when the alarm should go off based on their choice
        switch (ReminderPicker.SelectedIndex)
        {
            case 0: notificationTime = finalDueDate; break;                // At deadline
            case 1: notificationTime = finalDueDate.AddHours(-1); break;   // 1 hour before
            case 2: notificationTime = finalDueDate.AddDays(-1); break;    // 1 day before
            case 3: notificationTime = finalDueDate.AddDays(-7); break;    // 1 week before
            case 4: notificationTime = null; break;                        // No reminder
        }

        // Only schedule if a valid time was selected AND the time isn't already in the past
        if (notificationTime.HasValue && notificationTime.Value > DateTime.Now)
        {
            var request = new NotificationRequest
            {
                NotificationId = new Random().Next(1000, 99999), // Unique ID so alarms don't overwrite each other
                Title = "🚨 Assignment Due Soon",
                Description = $"Your task '{title}' for {subject} is due soon!",
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = notificationTime.Value
                }
            };

            // Ask for permissions if we don't have them yet
            if (await LocalNotificationCenter.Current.AreNotificationsEnabled() == false)
            {
                await LocalNotificationCenter.Current.RequestNotificationPermission();
            }

            await LocalNotificationCenter.Current.Show(request);
        }
        else if (notificationTime.HasValue && notificationTime.Value <= DateTime.Now)
        {
            // Edge Case: They picked "1 week before" but the task is due tomorrow
            await DisplayAlert("Reminder Skipped", "The reminder time has already passed, so no notification will be scheduled.", "OK");
        }
        // -------------------------------

        await LoadTasksAsync();

        // Reset the form
        TitleEntry.Text = string.Empty;
        SubjectEntry.Text = string.Empty;
        DueDatePicker.Date = DateTime.Today;
        DueTimePicker.Time = new TimeSpan(23, 59, 0);
        ReminderPicker.SelectedIndex = 2;

        await DisplayAlert("Success", $"'{title}' has been added to your tasks.", "OK");
    }

    private async void OnCompleteSwipeItemInvoked(object sender, EventArgs e)
    {
        if (sender is SwipeItem swipeItem && swipeItem.CommandParameter is TaskItem task)
        {
            task.IsCompleted = true;
            task.CompletedAt = DateTime.Now;

            await _taskDatabase.SaveTaskAsync(task);
            await LoadTasksAsync();

            await DisplayAlert("Task Completed", $"Great job finishing {task.Title}!", "OK");
        }
    }

    private async void OnDeleteTaskClicked(object sender, EventArgs e)
    {
        if (sender is SwipeItem swipeItem && swipeItem.CommandParameter is TaskItem task)
        {
            bool answer = await DisplayAlert("Confirm Delete", $"Are you sure you want to delete {task.Title}?", "Yes", "Cancel");

            if (answer)
            {
                await _taskDatabase.DeleteTaskAsync(task);
                await LoadTasksAsync();
            }
        }
    }
}