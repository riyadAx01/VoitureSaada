using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using VoitureSaada.Monitoring.Services;

namespace VoitureSaada.Monitoring.Views
{
    public partial class SettingsView : UserControl
    {
        private readonly DatabaseHelper _dbHelper;

        public SettingsView()
        {
            InitializeComponent();
            _dbHelper = new DatabaseHelper();
            
            // Check database connection on load
            CheckDatabaseConnection();
            
            // Wire up dark mode toggle
            DarkModeToggle.Checked += DarkModeToggle_Changed;
            DarkModeToggle.Unchecked += DarkModeToggle_Changed;
        }

        private void DarkModeToggle_Changed(object sender, RoutedEventArgs e)
        {
            // Theme toggle is handled by MainWindow - this is just for visual feedback
            // In a real app, you'd save the preference and apply it application-wide
        }

        private async void CheckDatabaseConnection()
        {
            try
            {
                var result = await _dbHelper.ExecuteScalarAsync("SELECT 1");
                if (result != null)
                {
                    UpdateConnectionStatus(true);
                }
                else
                {
                    UpdateConnectionStatus(false);
                }
            }
            catch
            {
                UpdateConnectionStatus(false);
            }
        }

        private void UpdateConnectionStatus(bool isConnected)
        {
            if (isConnected)
            {
                DbStatusText.Text = "Connected";
                DbStatusText.Foreground = Application.Current.Resources["SuccessBrush"] as SolidColorBrush 
                    ?? new SolidColorBrush(Color.FromRgb(0x3F, 0xB9, 0x50));
            }
            else
            {
                DbStatusText.Text = "Disconnected";
                DbStatusText.Foreground = Application.Current.Resources["ErrorBrush"] as SolidColorBrush 
                    ?? new SolidColorBrush(Color.FromRgb(0xF8, 0x51, 0x49));
            }
        }

        private async void TestConnection_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null)
            {
                button.IsEnabled = false;
                button.Content = "Testing...";
            }

            try
            {
                var result = await _dbHelper.ExecuteScalarAsync("SELECT 1");
                
                if (result != null)
                {
                    UpdateConnectionStatus(true);
                    MessageBox.Show("Database connection successful!", "Connection Test", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    UpdateConnectionStatus(false);
                    MessageBox.Show("Database connection failed. Server returned null.", "Connection Test", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                UpdateConnectionStatus(false);
                MessageBox.Show($"Database connection failed:\n{ex.Message}", "Connection Test", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                if (button != null)
                {
                    button.IsEnabled = true;
                    button.Content = "Test Connection";
                }
            }
        }

        private async void ExportCars_Click(object sender, RoutedEventArgs e)
        {
            await ExportDataToCsv("SELECT * FROM Cars", "Cars_Export");
        }

        private async void ExportReservations_Click(object sender, RoutedEventArgs e)
        {
            await ExportDataToCsv(@"
                SELECT r.Id, u.Username, c.Brand + ' ' + c.Model as Vehicle, 
                       r.StartDate, r.EndDate, r.TotalPrice, r.Status
                FROM Reservations r
                JOIN Users u ON r.UserId = u.Id
                JOIN Cars c ON r.CarId = c.Id", "Reservations_Export");
        }

        private async void ExportCollections_Click(object sender, RoutedEventArgs e)
        {
            await ExportDataToCsv("SELECT * FROM Collections", "Collections_Export");
        }

        private async System.Threading.Tasks.Task ExportDataToCsv(string query, string defaultFileName)
        {
            try
            {
                var saveDialog = new SaveFileDialog
                {
                    Filter = "CSV Files (*.csv)|*.csv",
                    FileName = $"{defaultFileName}_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    DataTable dt = await _dbHelper.ExecuteQueryAsync(query);
                    
                    var sb = new StringBuilder();
                    
                    // Header row
                    var columnNames = new string[dt.Columns.Count];
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        columnNames[i] = dt.Columns[i].ColumnName;
                    }
                    sb.AppendLine(string.Join(",", columnNames));
                    
                    // Data rows
                    foreach (DataRow row in dt.Rows)
                    {
                        var values = new string[dt.Columns.Count];
                        for (int i = 0; i < dt.Columns.Count; i++)
                        {
                            string value = row[i]?.ToString() ?? "";
                            // Escape quotes and wrap in quotes if contains comma
                            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n"))
                            {
                                value = "\"" + value.Replace("\"", "\"\"") + "\"";
                            }
                            values[i] = value;
                        }
                        sb.AppendLine(string.Join(",", values));
                    }
                    
                    File.WriteAllText(saveDialog.FileName, sb.ToString(), Encoding.UTF8);
                    
                    MessageBox.Show($"Data exported successfully!\n\n{dt.Rows.Count} records exported to:\n{saveDialog.FileName}", 
                        "Export Complete", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting data:\n{ex.Message}", "Export Failed", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
