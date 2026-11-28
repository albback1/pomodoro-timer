using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Data.Sqlite;

namespace PomodoroTimer;

public partial class MainWindow : Window, INotifyPropertyChanged
{
    private readonly TimerSession session = new(TimeProvider.System);
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromMilliseconds(100) };
    private int workTime = 25;
    private int count = 4;
    private int breakTime = 5;
    private int relaxTime = 10;

    public string StatusImageSource { get; private set; } = Image("Hello!");
    public string ToggleButtonImageSource { get; private set; } = Image("PlayButton");

    public int Time
    {
        get => workTime;
        set
        {
            SetSetting(ref workTime, value);
            if (!session.HasStarted && session.Phase == TimerPhase.Work)
            {
                session.Reset(workTime);
                RefreshTimer();
            }
        }
    }

    public int Count { get => count; set => SetSetting(ref count, value); }
    public int BreakTime { get => breakTime; set => SetSetting(ref breakTime, value); }
    public int RelaxTime { get => relaxTime; set => SetSetting(ref relaxTime, value); }

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
        LoadSettings();
        session.Reset(Time);
        RefreshTimer();
        timer.Tick += TimerTick;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
    }

    private static string Image(string name) =>
        $"pack://application:,,,/PomodoroTimer;component/Images/{name}.svg";

    private void SetSetting(ref int field, int value, [CallerMemberName] string? name = null)
    {
        if (field == value)
            return;
        field = value;
        OnPropertyChanged(name);
    }

    private void OpenSettings_Click(object sender, RoutedEventArgs e)
    {
        if (SettingsPanel.Content is SettingsControl settings)
            settings.Visibility = Visibility.Visible;
    }

    private void OpenStatistics_Click(object sender, RoutedEventArgs e)
    {
        if (StatisticsPanel.Content is StatisticsControl statistics)
        {
            statistics.LoadCalendar();
            statistics.Visibility = Visibility.Visible;
        }
    }

    internal bool SaveSettings()
    {
        try
        {
            var settings = new AppSettings(Time, BreakTime, RelaxTime, Count);
            App.WriteSettings(JsonSerializer.Serialize(settings));
            return true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, $"Could not save settings.\n{error.Message}", "Pomodoro");
            return false;
        }
    }

    private void LoadSettings()
    {
        try
        {
            string path = App.DataPath("settings.json");
            if (!File.Exists(path))
                return;
            var settings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(path));
            if (settings is null)
                return;
            workTime = settings.WorkTime is >= 5 and <= 60 && settings.WorkTime % 5 == 0 ? settings.WorkTime : workTime;
            breakTime = settings.BreakTime is >= 1 and <= 10 ? settings.BreakTime : breakTime;
            relaxTime = settings.RelaxTime is >= 5 and <= 60 && settings.RelaxTime % 5 == 0 ? settings.RelaxTime : relaxTime;
            count = settings.PeriodCount is >= 1 and <= 10 ? settings.PeriodCount : count;
            OnPropertyChanged(string.Empty);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
        {
            MessageBox.Show($"Could not read settings. Defaults will be used.\n{error.Message}", "Pomodoro");
        }
    }

    private sealed record AppSettings(int WorkTime, int BreakTime, int RelaxTime, int PeriodCount);

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    private void RecordWork()
    {
        int minutes = session.WorkedMinutes;
        if (minutes == 0)
            return;
        try
        {
            App.Database.UpdateWorkResultInDatabase(minutes);
        }
        catch (SqliteException error)
        {
            MessageBox.Show(this, $"Could not save this work interval.\n{error.Message}", "Pomodoro");
        }
    }

    private void TimerTick(object? sender, EventArgs e)
    {
        if (session.Remaining > TimeSpan.Zero)
        {
            RefreshTimer();
            return;
        }

        timer.Stop();
        session.Pause();
        RecordWork();
        session.Complete(Time, BreakTime, RelaxTime, Count);
        RefreshTimer();

        string message = session.Phase switch
        {
            TimerPhase.Work => "Time to work!",
            TimerPhase.ShortBreak => "Time for a break!",
            _ => "Time for a long break!"
        };
        var notification = new CustomMessageBox(message, session.Phase == TimerPhase.Work) { Owner = this };
        notification.ShowDialog();
        if (!IsLoaded)
            return;
        if (notification.SkipBreak)
            session.BeginNextWork(Time);
        StartTimer();
    }

    private void ResetButton_Click(object sender, RoutedEventArgs e)
    {
        timer.Stop();
        session.Pause();
        RecordWork();
        session.Reset(Time);
        RefreshTimer();
    }

    private void ToggleButton_Click(object sender, RoutedEventArgs e)
    {
        if (session.IsRunning)
        {
            if (session.Remaining == TimeSpan.Zero)
            {
                TimerTick(sender, e);
                return;
            }
            timer.Stop();
            session.Pause();
            RefreshTimer();
        }
        else
        {
            StartTimer();
        }
    }

    private void StartTimer()
    {
        session.Start();
        RefreshTimer();
        timer.Start();
    }

    protected override void OnClosed(EventArgs e)
    {
        timer.Stop();
        base.OnClosed(e);
    }

    private void RefreshTimer()
    {
        int seconds = (int)Math.Ceiling(session.Remaining.TotalSeconds);
        TimeTextBlock.Text = $"{seconds / 60:D2}:{seconds % 60:D2}";
        int currentWork = session.CompletedWork + (session.Phase == TimerPhase.Work && session.HasStarted ? 1 : 0);
        CurrentPomodoroBlock.Text = currentWork.ToString();

        string status = session.Phase switch
        {
            TimerPhase.ShortBreak => "Break!",
            TimerPhase.LongBreak => "Chill!",
            _ => session.HasStarted ? "Work!" : "Hello!"
        };
        if (session.HasStarted && !session.IsRunning)
            status = "Pause!";

        string statusImage = Image(status);
        if (StatusImageSource != statusImage)
        {
            StatusImageSource = statusImage;
            OnPropertyChanged(nameof(StatusImageSource));
        }

        string toggleImage = Image(session.IsRunning ? "PauseButton" : "PlayButton");
        if (ToggleButtonImageSource != toggleImage)
        {
            ToggleButtonImageSource = toggleImage;
            OnPropertyChanged(nameof(ToggleButtonImageSource));
        }

        toSettings.IsEnabled = !session.IsRunning || session.Phase != TimerPhase.Work;
        toStatistics.IsEnabled = toSettings.IsEnabled;
    }
}
