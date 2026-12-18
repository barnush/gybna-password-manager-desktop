using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;
using Npgsql;

namespace gybna_password_manager_desktop
{
    public partial class MainWindow : Window
    {
        private const int maxRows = 500;

        private readonly ActivityLogReader reader;
        private readonly ObservableCollection<ActivityLog> logs = new ObservableCollection<ActivityLog>();
        private readonly DispatcherTimer timer = new DispatcherTimer();
        private readonly ICollectionView logsView;

        public MainWindow(string connectionString)
        {
            InitializeComponent();
            reader = new ActivityLogReader(connectionString);
            logList.ItemsSource = logs;
            logsView = CollectionViewSource.GetDefaultView(logs);
            logsView.Filter = LogMatchesSearch;
            searchBox.TextChanged += SearchBox_TextChanged;
            timer.Interval = TimeSpan.FromSeconds(3);
            timer.Tick += Timer_Tick;
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await UpdateLogsAsync();
            timer.Start();
        }

        private async void Timer_Tick(object sender, EventArgs e)
        {
            timer.Stop();
            await UpdateLogsAsync();
            timer.Start();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            logsView.Refresh();
        }

        private bool LogMatchesSearch(object item)
        {
            string search = searchBox.Text.Trim().ToLower();
            if (search == "")
            {
                return true;
            }

            ActivityLog log = (ActivityLog)item;
            return (log.UserEmail != null && log.UserEmail.ToLower().Contains(search))
                || (log.UserName != null && log.UserName.ToLower().Contains(search))
                || (log.IpAddress != null && log.IpAddress.ToLower().Contains(search));
        }

        private async Task UpdateLogsAsync()
        {
            try
            {
                List<ActivityLog> newLogs;
                if (logs.Count == 0)
                {
                    newLogs = await reader.LoadLatestAsync(100);
                    newLogs.Reverse();
                }
                else
                {
                    newLogs = await reader.LoadNewerThanAsync(logs[0].Id);
                }

                foreach (ActivityLog log in newLogs)
                {
                    logs.Insert(0, log);
                }

                while (logs.Count > maxRows)
                {
                    logs.RemoveAt(logs.Count - 1);
                }

                lastUpdatedText.Text = "Last updated: " + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception exception) when (exception is NpgsqlException || exception is SocketException || exception is TimeoutException)
            {
                Debug.WriteLine(exception.Message);
            }
        }
    }
}
