using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;

namespace gybna_password_manager_desktop
{
    public partial class MainWindow : Window
    {
        private readonly string connectionString;

        public MainWindow(string connectionString)
        {
            InitializeComponent();
            this.connectionString = connectionString;
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            ActivityLogReader reader = new ActivityLogReader(connectionString);

            List<ActivityLog> latestLogs = await reader.LoadLatestAsync(10);
            Debug.WriteLine("Latest " + latestLogs.Count + " rows:");
            foreach (ActivityLog log in latestLogs)
            {
                Debug.WriteLine(log.Id + " | " + log.CreatedAt + " | " + log.Event + " | " + log.UserEmail + " | " + log.IpAddress);
            }

            if (latestLogs.Count > 0)
            {
                long middleId = latestLogs[latestLogs.Count / 2].Id;
                List<ActivityLog> newerLogs = await reader.LoadNewerThanAsync(middleId);
                Debug.WriteLine("Rows newer than " + middleId + ": " + newerLogs.Count);
                foreach (ActivityLog log in newerLogs)
                {
                    Debug.WriteLine(log.Id + " | " + log.Event);
                }
            }
        }
    }
}
