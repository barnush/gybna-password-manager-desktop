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
        }
    }
}
