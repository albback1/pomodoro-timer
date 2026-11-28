using System.Globalization;
using Microsoft.Data.Sqlite;

namespace PomodoroTimer.Data;

public sealed class Database
{
    private readonly string connectionString;

    public Database(string path)
    {
        connectionString = new SqliteConnectionStringBuilder { DataSource = path }.ToString();
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS WorkIntervals (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                TotalTime INTEGER NOT NULL,
                Date TEXT NOT NULL
            );
            """;
        command.ExecuteNonQuery();
    }

    internal static void Backup(string source, string destination)
    {
        using var original = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = source, Mode = SqliteOpenMode.ReadOnly, Pooling = false
        }.ToString());
        using var copy = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = destination, Pooling = false
        }.ToString());
        original.Open();
        copy.Open();
        original.BackupDatabase(copy);
    }

    public void UpdateWorkResultInDatabase(int minutes)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        // The calendar sums rows by day. An insert avoids the old read/modify/write race.
        command.CommandText = "INSERT INTO WorkIntervals (Date, TotalTime) VALUES ($date, $minutes);";
        command.Parameters.AddWithValue("$date", FormatDate(DateOnly.FromDateTime(DateTime.Today)));
        command.Parameters.AddWithValue("$minutes", minutes);
        command.ExecuteNonQuery();
    }

    public Dictionary<DateOnly, long> GetMonthTotals(DateOnly first)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Date, SUM(TotalTime) FROM WorkIntervals
            WHERE Date >= $first AND Date <= $last
            GROUP BY Date;
            """;
        command.Parameters.AddWithValue("$first", FormatDate(first));
        command.Parameters.AddWithValue("$last", FormatDate(first.AddDays(DateTime.DaysInMonth(first.Year, first.Month) - 1)));
        using var reader = command.ExecuteReader();
        var results = new Dictionary<DateOnly, long>();
        while (reader.Read())
        {
            if (DateOnly.TryParseExact(reader.GetString(0), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var date))
                results.Add(date, reader.GetInt64(1));
        }
        return results;
    }

    private static string FormatDate(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
