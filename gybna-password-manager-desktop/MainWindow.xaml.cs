using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;

namespace gybna_password_manager_desktop
{
    public partial class MainWindow : Window
    {
        private readonly ActivityLogReader reader;
        private readonly ObservableCollection<ActivityLog> logs = new ObservableCollection<ActivityLog>();

        public MainWindow(string connectionString)
        {
            InitializeComponent();
            reader = new ActivityLogReader(connectionString);
            logList.ItemsSource = logs;
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            List<ActivityLog> latestLogs = await reader.LoadLatestAsync(100);
            foreach (ActivityLog log in latestLogs)
            {
                logs.Add(log);
            }
        }
    }
}
