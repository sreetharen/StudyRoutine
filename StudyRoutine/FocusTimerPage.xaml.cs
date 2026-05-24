using StudyRoutine.Data;
using StudyRoutine.Models;

namespace StudyRoutine;

public partial class FocusTimerPage : ContentPage
{
    private readonly TaskDatabase _database;

    private IDispatcherTimer? _timer;
    private TimeSpan _remainingTime = TimeSpan.Zero;
    private TimeSpan _originalTime = TimeSpan.Zero;
    private DateTime _targetEndTime;

    private bool _isRunning = false;
    private string _currentSubject = string.Empty;

    // Define clear states for our UI
    private enum TimerState { Ready, Running, Paused }

    public FocusTimerPage(TaskDatabase database)
    {
        InitializeComponent();
        _database = database;

        DurationPicker.SelectedIndex = 1; // default = 25 minutes
        UpdateTimerLabel();
        SetUIState(TimerState.Ready);
    }

    // Helper method to keep buttons logically correct AND lock the input field
    private void SetUIState(TimerState state)
    {
        switch (state)
        {
            case TimerState.Ready:
                StartBtn.IsVisible = true;
                PauseBtn.IsVisible = false;
                ResumeBtn.IsVisible = false;
                ResetBtn.IsVisible = false;
                SubjectEntry.IsEnabled = true; // Unlock the text box
                break;
            case TimerState.Running:
                StartBtn.IsVisible = false;
                PauseBtn.IsVisible = true;
                ResumeBtn.IsVisible = false;
                ResetBtn.IsVisible = true;
                SubjectEntry.IsEnabled = false; // Lock the text box
                break;
            case TimerState.Paused:
                StartBtn.IsVisible = false;
                PauseBtn.IsVisible = false;
                ResumeBtn.IsVisible = true;
                ResetBtn.IsVisible = true;
                SubjectEntry.IsEnabled = false; // Keep text box locked
                break;
        }
    }

    private void CreateTimer()
    {
        _timer?.Stop();

        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += OnTimerTick;
    }

    private async void OnTimerTick(object? sender, EventArgs e)
    {
        _remainingTime = _targetEndTime - DateTime.Now;

        if (_remainingTime > TimeSpan.Zero)
        {
            UpdateTimerLabel();
        }
        else
        {
            _timer?.Stop();
            _isRunning = false;
            SessionStatusLabel.Text = "Session completed!";
            SetUIState(TimerState.Ready);

            var completedSession = new FocusSessionItem
            {
                Subject = _currentSubject,
                DurationMinutes = (int)_originalTime.TotalMinutes,
                CompletedAt = DateTime.Now
            };

            await _database.SaveFocusSessionAsync(completedSession);

            try
            {
                Vibration.Default.Vibrate(TimeSpan.FromSeconds(2));
            }
            catch (Exception ex)
            {
                await DisplayAlert("Vibration Error", $"Reason: {ex.Message}", "OK");
            }

            await DisplayAlert("Completed", $"{_currentSubject} focus session completed and saved.", "OK");

            _remainingTime = TimeSpan.Zero;
            _originalTime = TimeSpan.Zero;

            // CLEAR THE TEXT BOX AFTER COMPLETION
            SubjectEntry.Text = string.Empty;

            UpdateTimerLabel();
        }
    }

    private void UpdateTimerLabel()
    {
        if (_remainingTime < TimeSpan.Zero)
            _remainingTime = TimeSpan.Zero;

        TimerLabel.Text = _remainingTime.ToString(@"mm\:ss");
    }

    private TimeSpan GetSelectedDuration()
    {
        return DurationPicker.SelectedIndex switch
        {
            0 => TimeSpan.FromMinutes(1),
            1 => TimeSpan.FromMinutes(25),
            2 => TimeSpan.FromMinutes(30),
            3 => TimeSpan.FromMinutes(45),
            4 => TimeSpan.FromMinutes(60),
            _ => TimeSpan.FromMinutes(25)
        };
    }

    private async void OnStartClicked(object sender, EventArgs e)
    {
        string subject = SubjectEntry.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(subject))
        {
            await DisplayAlert("Validation Error", "Subject is required.", "OK");
            return;
        }

        _currentSubject = subject;
        _originalTime = GetSelectedDuration();
        _remainingTime = _originalTime;
        _targetEndTime = DateTime.Now.Add(_remainingTime);

        CreateTimer();
        _timer?.Start();

        _isRunning = true;
        SessionStatusLabel.Text = $"Running: {_currentSubject}";
        UpdateTimerLabel();
        SetUIState(TimerState.Running);
    }

    private void OnPauseClicked(object sender, EventArgs e)
    {
        if (!_isRunning || _timer is null) return;

        _timer.Stop();
        _isRunning = false;
        SessionStatusLabel.Text = "Timer paused.";
        SetUIState(TimerState.Paused);
    }

    private void OnResumeClicked(object sender, EventArgs e)
    {
        if (_remainingTime == TimeSpan.Zero) return;

        _targetEndTime = DateTime.Now.Add(_remainingTime);

        CreateTimer();
        _timer?.Start();

        _isRunning = true;
        SessionStatusLabel.Text = $"Resumed: {_currentSubject}";
        SetUIState(TimerState.Running);
    }

    private void OnResetClicked(object sender, EventArgs e)
    {
        _timer?.Stop();
        _isRunning = false;
        _remainingTime = TimeSpan.Zero;
        _originalTime = TimeSpan.Zero;
        _currentSubject = string.Empty;

        // CLEAR THE TEXT BOX ON MANUAL RESET
        SubjectEntry.Text = string.Empty;

        TimerLabel.Text = "00:00";
        SessionStatusLabel.Text = "Choose a duration and start.";
        SetUIState(TimerState.Ready);
    }
}