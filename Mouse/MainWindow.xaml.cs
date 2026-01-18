using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace MouseJuggler
{
    public partial class MainWindow : Window
    {
        private CancellationTokenSource _cancellationTokenSource;

        // Importing Windows API to simulate mouse movement
        [DllImport("user32.dll")]
        static extern bool SetCursorPos(int X, int Y);

        [DllImport("user32.dll")]
        static extern bool GetCursorPos(out POINT lpPoint);

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
        }

        public MainWindow()
        {
            InitializeComponent();
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (_cancellationTokenSource != null)
            {
                MessageBox.Show("Mouse juggler is already running.");
                return;
            }

            if (!int.TryParse(DelayTextBox.Text, out int delaySeconds) || delaySeconds <= 0)
            {
                MessageBox.Show("Please enter a valid positive number for the delay.");
                return;
            }

            // Disable Start button and enable Stop button
            StartButton.IsEnabled = false;
            StopButton.IsEnabled = true;

            _cancellationTokenSource = new CancellationTokenSource();
            var token = _cancellationTokenSource.Token;

            Task.Run(() => JuggleMouse(delaySeconds, token), token);
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource = null;

            // Enable Start button and disable Stop button
            StartButton.IsEnabled = true;
            StopButton.IsEnabled = false;
        }

        private void JuggleMouse(int delaySeconds, CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                // Get current mouse position
                GetCursorPos(out POINT currentPos);

                // Move mouse slightly
                SetCursorPos(currentPos.X + 2, currentPos.Y + 2);
                Thread.Sleep(500); // Short pause for smooth movement
                SetCursorPos(currentPos.X, currentPos.Y);

                // Wait for the specified delay
                Thread.Sleep(delaySeconds * 1000);
            }
        }
    }
}
