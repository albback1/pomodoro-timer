using System.IO;
using System.Windows;
using Microsoft.Data.Sqlite;
using PomodoroTimer.Data;

namespace PomodoroTimer;

public partial class App : Application
{
    private static readonly string DataDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PomodoroTimer");

    public static Database Database { get; private set; } = null!;

    internal static string DataPath(string name) => Path.Combine(DataDirectory, name);

    private static string? LegacyPath(string name) =>
        new[] { Path.Combine(AppContext.BaseDirectory, name), Path.GetFullPath(name) }
            .FirstOrDefault(File.Exists);

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        try
        {
            Directory.CreateDirectory(DataDirectory);
            string settings = DataPath("settings.json");
            if (!File.Exists(settings) && LegacyPath("settings.json") is { } oldSettings)
                InstallFile(settings, temporary => File.Copy(oldSettings, temporary));

            string database = DataPath("pomodoro.db");
            if (!File.Exists(database) && LegacyPath("pomodoro.db") is { } oldDatabase)
                InstallFile(database, temporary => PomodoroTimer.Data.Database.Backup(oldDatabase, temporary));

            Database = new Database(database);
            MainWindow = new MainWindow();
            MainWindow.Show();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or SqliteException)
        {
            MessageBox.Show($"Could not open Pomodoro data.\n{error.Message}", "Pomodoro");
            Shutdown(1);
        }
    }

    internal static void WriteSettings(string json) =>
        WriteFile(DataPath("settings.json"), temporary => File.WriteAllText(temporary, json), overwrite: true);

    private static void InstallFile(string destination, Action<string> create) =>
        WriteFile(destination, create, overwrite: false);

    private static void WriteFile(string destination, Action<string> create, bool overwrite)
    {
        string temporary = DataPath($"{Guid.NewGuid():N}.tmp");
        try
        {
            create(temporary);
            try
            {
                File.Move(temporary, destination, overwrite);
            }
            catch (IOException) when (!overwrite && File.Exists(destination))
            {
                // Another process already migrated this file.
            }
        }
        finally
        {
            File.Delete(temporary);
        }
    }
}
