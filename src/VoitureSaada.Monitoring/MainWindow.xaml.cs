using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using VoitureSaada.Monitoring.Views;

namespace VoitureSaada.Monitoring
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
            // Load default view
            LoadView(new UserDashboardView());
        }

        private void Tab_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is not RadioButton tab) return;

            // Load appropriate view based on tab
            UserControl? view = tab.Name switch
            {
                "TabDashboard" => new UserDashboardView(),
                "TabVehicles" => new VehicleManagementView(),
                "TabCollections" => new CollectionsView(),
                "TabFleet" => new FleetOverviewView(),
                "TabStatistics" => new StatisticsView(),
                "TabSettings" => new SettingsView(),
                _ => null
            };

            if (view != null)
            {
                LoadView(view);
            }
        }

        private void LoadView(UserControl view)
        {
            if (MainContent == null) return;
            MainContent.Content = view;
            
            // Trigger page transition animation
            var storyboard = (Storyboard)FindResource("PageTransition");
            storyboard.Begin();
        }

        private bool _isDark = true;

        private void ToggleTheme_Click(object sender, RoutedEventArgs e)
        {
            _isDark = !_isDark;
            
            // Update theme colors
            if (_isDark)
            {
                UpdateBrush("WindowBackgroundBrush", "#0D1117");
                UpdateBrush("CardBackgroundBrush", "#161B22");
                UpdateBrush("SurfaceBrush", "#1C2128");
                UpdateBrush("TextPrimaryBrush", "#E6EDF3");
                UpdateBrush("TextSecondaryBrush", "#8B949E");
                UpdateBrush("BorderBrush", "#30363D");
            }
            else
            {
                UpdateBrush("WindowBackgroundBrush", "#F6F8FA");
                UpdateBrush("CardBackgroundBrush", "#FFFFFF");
                UpdateBrush("SurfaceBrush", "#F6F8FA");
                UpdateBrush("TextPrimaryBrush", "#24292F");
                UpdateBrush("TextSecondaryBrush", "#57606A");
                UpdateBrush("BorderBrush", "#D0D7DE");
            }
        }

        private void UpdateBrush(string key, string colorHex)
        {
            if (Application.Current.Resources[key] is SolidColorBrush brush)
            {
                var color = (Color)ColorConverter.ConvertFromString(colorHex);
                brush.Color = color;
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                LoginWindow loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }
    }
}