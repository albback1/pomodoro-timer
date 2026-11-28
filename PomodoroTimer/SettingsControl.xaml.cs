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
using System.IO;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace PomodoroTimer
{
    /// <summary>
    /// Логика взаимодействия для SettingsControl.xaml
    /// </summary>
    public partial class SettingsControl : UserControl, INotifyPropertyChanged
    {
        public SettingsControl()
        {
            InitializeComponent();
        }


        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = DataContext as MainWindow;
            if (mainWindow != null)
            {
                if (mainWindow.SaveSettings())
                    MessageBox.Show("Настройки сохранены!");
            }
        }

        private void UpRelax_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = DataContext as MainWindow;
            if (mainWindow != null)
            {
                if (mainWindow.RelaxTime < 60)
                {
                    mainWindow.RelaxTime += 5;
                }
                else
                {
                    mainWindow.RelaxTime = 5;
                }
            }
        }

        private void DownRelax_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = DataContext as MainWindow;
            if (mainWindow != null)
            {
                if (mainWindow.RelaxTime > 5)
                {
                    mainWindow.RelaxTime -= 5;
                }
                else
                {
                    mainWindow.RelaxTime = 60;
                }
            }
        }

        private void UpBreakButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = DataContext as MainWindow;
            if (mainWindow != null)
            {
                if (mainWindow.BreakTime < 10)
                {
                    mainWindow.BreakTime++;
                }
                else
                {
                    mainWindow.BreakTime = 1;
                }
            }
        }

        private void DownBreakButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = DataContext as MainWindow;
            if (mainWindow != null)
            {
                if (mainWindow.BreakTime > 1)
                {
                    mainWindow.BreakTime--;
                }
                else
                {
                    mainWindow.BreakTime = 10;
                }
            }
        }

        private void UpTimeButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = DataContext as MainWindow;
            if (mainWindow != null)
            {

                
                if (mainWindow.Time < 60)
                {
                    mainWindow.Time += 5;
                }
                else
                {
                    mainWindow.Time = 5;
                }
                


            }
        }

        private void DownTimeButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = DataContext as MainWindow;
            if (mainWindow != null)
            {
                
                if (mainWindow.Time > 5)
                {
                    mainWindow.Time -= 5;
                }
                else
                {
                    mainWindow.Time = 60;
                }
            }
        }

        private void UpCountButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = DataContext as MainWindow;
            if (mainWindow != null)
            {
                if (mainWindow.Count < 10)
                {
                    mainWindow.Count++;
                }
                else
                {
                    mainWindow.Count = 1;
                }
            }
        }

        private void DownCountButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = DataContext as MainWindow;
            if (mainWindow != null)
            {
                if (mainWindow.Count > 1)
                {
                    mainWindow.Count--;
                }
                else
                {
                    mainWindow.Count = 10;
                }
            }
        }

        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            this.Visibility = Visibility.Collapsed;
        }


        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string ? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


        private void GoToGitHub_Click(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://github.com/albback1") { UseShellExecute = true });
        }

    }
}
