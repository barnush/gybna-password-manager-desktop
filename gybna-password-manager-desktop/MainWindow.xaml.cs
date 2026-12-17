using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Threading;

namespace gybna_password_manager_desktop
{
    public partial class MainWindow : Window
    {
        private const int maxRows = 500;

        private readonly ActivityLogReader reader;
        private readonly ObservableCollection<ActivityLog> logs = new ObservableCollection<ActivityLog>();
        private readonly DispatcherTimer timer = new DispatcherTimer();

        public MainWindow(string connectionString)
        {
            InitializeComponent();
            reader = new ActivityLogReader(connectionString);
            logList.ItemsSource = logs;
            timer.Interval = TimeSpan.FromSeconds(3);
            timer.Tick += Timer_Tick;
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            List<ActivityLog> latestLogs = await reader.LoadLatestAsync(100);
            foreach (ActivityLog log in latestLogs)
            {
                logs.Add(log);
            }

            timer.Start();
        }

        private async void Timer_Tick(object sender, EventArgs e)
        {
            timer.Stop();

            long lastId = 0;
            if (logs.Count > 0)
            {
                lastId = logs[0].Id;
            }

            List<ActivityLog> newLogs = await reader.LoadNewerThanAsync(lastId);
            foreach (ActivityLog log in newLogs)
            {
                logs.Insert(0, log);
            }

            while (logs.Count > maxRows)
            {
                logs.RemoveAt(logs.Count - 1);
            }

            timer.Start();
        }
    }
}
