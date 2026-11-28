using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.ComponentModel;
using System.Collections.ObjectModel;

using System.Globalization;
using static System.Net.Mime.MediaTypeNames;
using System.Windows.Controls.Primitives;
using System.Diagnostics;

namespace PomodoroTimer
{
    /// <summary>
    /// Логика взаимодействия для StatisticsControl.xaml
    /// </summary>
    public partial class StatisticsControl : UserControl
    {
        private DateTime _currentDate;
        public StatisticsControl()
        {
            InitializeComponent();
            _currentDate = DateTime.Today;

        }

        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            this.Visibility = Visibility.Collapsed;
        }

        public void LoadCalendar()
        {
             CalendarGrid.Children.Clear();

            // Устанавливаем заголовок месяца
            
            MonthHeader.Text = _currentDate.ToString("MMMM yyyy", CultureInfo.InvariantCulture);

            DateOnly first = new(_currentDate.Year, _currentDate.Month, 1);
            Dictionary<DateOnly, long> totals;
            try
            {
                totals = App.Database.GetMonthTotals(first);
            }
            catch (Microsoft.Data.Sqlite.SqliteException error)
            {
                MessageBox.Show($"Could not read statistics.\n{error.Message}", "Pomodoro");
                return;
            }

            // Определяем первый день месяца и его день недели
            DateTime firstDayOfMonth = new DateTime(_currentDate.Year , _currentDate.Month, 1);
            int dayOfWeek = ((int)firstDayOfMonth.DayOfWeek - 1 + 7) % 7; // 0 - понедельник, 1 - вторник и т.д.

                // Добавляем "пустые" дни до начала месяца
            for (int i = 0; i < dayOfWeek; i++)
            {
                AddDayToCalendar(null);
            }

            // Добавляем дни месяца
            int daysInMonth = DateTime.DaysInMonth(_currentDate.Year, _currentDate.Month);
            for (int day = 1; day <= daysInMonth; day++)
            {
                DateTime currentDate = new DateTime(_currentDate.Year, _currentDate.Month, day);
                DateOnly date = DateOnly.FromDateTime(currentDate);
                AddDayToCalendar(date, totals.GetValueOrDefault(date));
            }

            // Добавляем "пустые" дни в конце месяца, чтобы завершить последнюю неделю
            int totalCells = dayOfWeek + daysInMonth; // Общее количество ячеек (пустых + дней месяца)
            int remainingCells = (7 - (totalCells % 7)) % 7; // Оставшиеся ячейки для завершения недели

            for (int i = 0; i < remainingCells; i++)
            {
                    AddDayToCalendar(null);
            }
        }


        // Добавление дня в календарь
        private void AddDayToCalendar(DateOnly? date, long totalMinutes = 0)
        {
            var border = new Border
            {
                BorderBrush = new SolidColorBrush(Color.FromRgb(18, 58, 58)),
                BorderThickness = new Thickness(2),
                Margin = new Thickness(2),
                Padding = new Thickness(5)
            };

            var stackPanel = new StackPanel();
            string dateText = date?.ToString("dd") ?? "";
            string totalTimeText = totalMinutes == 0 ? "" : totalMinutes.ToString();

            var dateTextBlock = new TextBlock
            {
                Text = dateText,
                HorizontalAlignment = HorizontalAlignment.Center,
                FontFamily = new FontFamily("Franklin Gothic Demi"),
                Foreground = new SolidColorBrush(Color.FromRgb(255, 239, 239)),
                FontSize = 18,
                FontWeight = FontWeights.Bold
            };

            var separatorBorder = new Border
            {
                BorderBrush = new SolidColorBrush(Color.FromRgb(18, 58, 58)),
                BorderThickness = new Thickness(0, 0, 0, 3), // Верхняя граница
                Margin = new Thickness(0, 5, 0, 10) // Отступы сверху и снизу
            };

            var timeTextBlock = new TextBlock
            {
                Text = totalTimeText,
                HorizontalAlignment = HorizontalAlignment.Center,
                FontSize = 24,
                FontFamily = new FontFamily("Franklin Gothic Demi"),
                Foreground = new SolidColorBrush(Color.FromRgb(255, 239, 239)),
                FontWeight = FontWeights.Bold
            };

            stackPanel.Children.Add(dateTextBlock);
            stackPanel.Children.Add(separatorBorder);
            stackPanel.Children.Add(timeTextBlock);
            border.Child = stackPanel;

            CalendarGrid.Children.Add(border);
        }


        private void PrevMonthButton_Click(object sender, RoutedEventArgs e)
        {      
            if (_currentDate.Year == 1 && _currentDate.Month == 1)
                return;
            _currentDate = _currentDate.AddMonths(-1); // Переключаемся на предыдущий месяц
            LoadCalendar(); // Обновляем календарь
        }


        // Переключение на следующий месяц
        private void NextMonthButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentDate.Year == 9999 && _currentDate.Month == 12)
                return;
            _currentDate = _currentDate.AddMonths(1); // Переключаемся на следующий месяц
            LoadCalendar(); // Обновляем календарь
        }

    }
}
