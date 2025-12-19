using System;
using System.Windows;
using VoitureSaada.Monitoring.Services;

namespace VoitureSaada.Monitoring
{
    public partial class LoginWindow : Window
    {
        private readonly DatabaseHelper _dbHelper;
        private readonly PasswordHasher _passwordHasher;
        
        public LoginWindow()
        {
            InitializeComponent();
            _dbHelper = new DatabaseHelper();
            _passwordHasher = new PasswordHasher();
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text;
            string password = PasswordBox.Password;

            ErrorText.Visibility = Visibility.Collapsed;
            
            try 
            {
                if (_dbHelper == null) throw new InvalidOperationException("DatabaseHelper is not initialized.");
                if (_passwordHasher == null) throw new InvalidOperationException("PasswordHasher is not initialized.");

                // Validate credentials using database with password hashing
                bool isValid = await _dbHelper.ValidateAdminAsync(username ?? "", password ?? "", _passwordHasher);
                
                if (isValid)
                {
                    OpenMainWindow();
                }
                else
                {
                    ErrorText.Text = "Invalid credentials";
                    ErrorText.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                // If DB connection fails, show error
                ErrorText.Text = $"Login Error: {ex.Message}\n{ex.StackTrace}";
                ErrorText.ToolTip = ex.StackTrace;
                ErrorText.Visibility = Visibility.Visible;
            }
        }

        private void OpenMainWindow()
        {
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
