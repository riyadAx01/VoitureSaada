using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Controls;
using LiveCharts;
using LiveCharts.Wpf;
using VoitureSaada.Monitoring.Services;
using VoitureSaada.Monitoring.Models;

namespace VoitureSaada.Monitoring.Views
{
    public partial class UserDashboardView : UserControl
    {
        private readonly DatabaseHelper _dbHelper;

        public SeriesCollection? RevenueSeries { get; set; }
        public List<string>? DayLabels { get; set; }
        public Func<double, string>? YFormatter { get; set; }

        public UserDashboardView()
        {
            InitializeComponent();
            _dbHelper = new DatabaseHelper();
            
            _ = LoadDashboardData(); // Fire and forget for constructor
            DataContext = this;
        }

        private async Task LoadDashboardData()
        {
            try
            {
                // Load statistics
                await LoadStatistics();
                
                // Load users for recent activity
                await LoadRecentUsers();
                
                // Load revenue chart
                LoadRevenueChart();
                
                // Load fleet status pie chart
                await LoadFleetStatusChart();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading dashboard: {ex.Message}", "Error", 
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadStatistics()
        {
            // Total Users
            string userCountQuery = "SELECT COUNT(*) FROM Users";
            var userCountResult = await _dbHelper.ExecuteScalarAsync(userCountQuery);
            TxtTotalUsers.Text = userCountResult?.ToString() ?? "0";

            // Active Rentals (Verified status = currently active)
            string activeRentalsQuery = "SELECT COUNT(*) FROM Reservations WHERE Status = 'Verified'";
            var activeRentalsResult = await _dbHelper.ExecuteScalarAsync(activeRentalsQuery);
            TxtActiveRentals.Text = activeRentalsResult?.ToString() ?? "0";

            // Total Revenue (sum of all reservation prices)
            string revenueQuery = @"
                SELECT ISNULL(SUM(c.PricePerDay * (DATEDIFF(day, r.StartDate, r.EndDate) + 1)), 0) 
                FROM Reservations r 
                INNER JOIN Cars c ON r.CarId = c.Id 
                WHERE r.Status IN ('Verified', 'Completed')";
            var revenueResult = await _dbHelper.ExecuteScalarAsync(revenueQuery);
            TxtTotalRevenue.Text = revenueResult?.ToString() ?? "0";

            // Fleet Size
            string fleetSizeQuery = "SELECT COUNT(*) FROM Cars";
            var fleetSizeResult = await _dbHelper.ExecuteScalarAsync(fleetSizeQuery);
            TxtFleetSize.Text = fleetSizeResult?.ToString() ?? "0";

            // Available Vehicles
            string availableQuery = "SELECT COUNT(*) FROM Cars WHERE Status = 'Available'";
            var availableResult = await _dbHelper.ExecuteScalarAsync(availableQuery);
            TxtAvailableVehicles.Text = $"{availableResult ?? 0} available";
        }

        private async System.Threading.Tasks.Task LoadRecentUsers()
        {
            string query = "SELECT TOP 10 Id, Username, Email, Role, CreatedAt FROM Users ORDER BY CreatedAt DESC";
            var usersTable = await _dbHelper.ExecuteQueryAsync(query);
            
            var users = new List<UserViewModel>();
            foreach (DataRow row in usersTable.Rows)
            {
                users.Add(new UserViewModel
                {
                    Id = Convert.ToInt32(row["Id"]),
                    Username = row["Username"].ToString() ?? "",
                    Email = row["Email"].ToString() ?? "",
                    Role = row["Role"].ToString() ?? "",
                    CreatedAt = Convert.ToDateTime(row["CreatedAt"])
                });
            }
            
            UsersGrid.ItemsSource = users;
        }

        private void LoadRevenueChart()
        {
            // Sample data for last 7 days
            var values = new ChartValues<double> { 1200, 1500, 1800, 1400, 2100, 2400, 2800 };
            
            RevenueSeries = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Revenue",
                    Values = values,
                    Fill = System.Windows.Media.Brushes.Transparent,
                    Stroke = new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(0x21, 0x96, 0xF3)),
                    StrokeThickness = 3,
                    PointGeometrySize = 8
                }
            };

            DayLabels = new List<string> { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            YFormatter = value => value.ToString("N0") + " DH";
        }

        public SeriesCollection? FleetStatusSeries { get; set; }

        private async Task LoadFleetStatusChart()
        {
            try
            {
                string statusQuery = "SELECT Status, COUNT(*) as Count FROM Cars GROUP BY Status";
                DataTable dtStatus = await _dbHelper.ExecuteQueryAsync(statusQuery);

                var statusSeries = new SeriesCollection();
                var colors = new Dictionary<string, System.Windows.Media.Brush>
                {
                    { "Available", new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x3F, 0xB9, 0x50)) },
                    { "Rented", new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0xD2, 0x99, 0x22)) },
                    { "Maintenance", new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0xF8, 0x51, 0x49)) }
                };

                foreach (DataRow row in dtStatus.Rows)
                {
                    string status = row["Status"].ToString() ?? "Unknown";
                    double count = Convert.ToDouble(row["Count"]);
                    
                    var pieSeries = new PieSeries
                    {
                        Title = status,
                        Values = new ChartValues<double> { count },
                        DataLabels = true,
                        Fill = colors.ContainsKey(status) ? colors[status] : System.Windows.Media.Brushes.Gray
                    };
                    statusSeries.Add(pieSeries);
                }

                FleetStatusSeries = statusSeries;
            }
            catch
            {
                // Fallback to empty if DB not available
                FleetStatusSeries = new SeriesCollection();
            }
        }

        private void Search_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            // Implement search functionality
        }

        private async void Refresh_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            await LoadDashboardData();
        }
    }

    // Internal UserViewModel class removed in favor of Models/UserViewModel.cs
}
