using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PomodoroTimer
{
    /// <summary>
    /// Логика взаимодействия для CustomMessageBox.xaml
    /// </summary>
    public partial class CustomMessageBox : Window
    {
        public bool SkipBreak { get; private set; } = false;

        public CustomMessageBox(string message, bool isWorking)
        {
            InitializeComponent();
            StatusMessage.Text = message;

            // Управляем видимостью кнопки "Пропустить"
            SkipButton.Visibility = isWorking ? Visibility.Collapsed :  Visibility.Visible;

            // Центрируем окно на экране
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            this.Topmost = true;
            // Воспроизводим звук при открытии окна
            PlayNotificationSound();
        }

        private void PlayNotificationSound()
        {
            try
            {
                var soundUri = new Uri("pack://application:,,,/PomodoroTimer;component/Sounds/notification.wav", UriKind.Absolute);

                var player = new SoundPlayer(Application.GetResourceStream(soundUri).Stream);

                player.Play();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceWarning(ex.ToString());
                SystemSounds.Exclamation.Play();
            }
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            SkipBreak = false;
            this.Close();
        }

        private void SkipButton_Click(object sender, RoutedEventArgs e)
        {
            SkipBreak = true;
            this.Close();
        }
    }
}
