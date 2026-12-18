using System.Configuration;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Npgsql;

namespace gybna_password_manager_desktop
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            loginButton.Click += LoginButton_Click;
            passwordBox.KeyDown += PasswordBox_KeyDown;
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            await TryLoginAsync();
        }

        private async void PasswordBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && loginButton.IsEnabled)
            {
                await TryLoginAsync();
            }
        }

        private async Task TryLoginAsync()
        {
            if (usernameBox.Text == "" || passwordBox.Password == "")
            {
                MessageBox.Show("Wrong username or password.");
                return;
            }

            loginButton.IsEnabled = false;
            string connectionString = BuildConnectionString();
            bool loggedIn = false;

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                }
                loggedIn = true;
            }
            catch (PostgresException exception) when (exception.SqlState.StartsWith("28"))
            {
                MessageBox.Show("Wrong username or password.");
            }
            catch (NpgsqlException)
            {
                MessageBox.Show("Can't reach the database.");
            }

            if (!loggedIn)
            {
                loginButton.IsEnabled = true;
                return;
            }

            MainWindow mainWindow = new MainWindow(connectionString);
            mainWindow.Show();
            Close();
        }

        private string BuildConnectionString()
        {
            NpgsqlConnectionStringBuilder builder = new NpgsqlConnectionStringBuilder();
            builder.Host = ConfigurationManager.AppSettings["DatabaseHost"];
            builder.Port = int.Parse(ConfigurationManager.AppSettings["DatabasePort"]);
            builder.Database = ConfigurationManager.AppSettings["DatabaseName"];
            builder.Username = usernameBox.Text;
            builder.Password = passwordBox.Password;
            builder.SslMode = SslMode.Require;
            return builder.ConnectionString;
        }
    }
}
