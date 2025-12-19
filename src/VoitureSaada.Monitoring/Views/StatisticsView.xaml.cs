using System;
using System.Collections.Generic;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using LiveCharts;
using LiveCharts.Wpf;
using VoitureSaada.Monitoring.Services;

namespace VoitureSaada.Monitoring.Views
{
    public partial class StatisticsView : UserControl
    {
        private readonly DatabaseHelper _dbHelper;
        private int _selectedDays = 30; // Default to last 30 days

        public SeriesCollection RevenueSeries { get; set; } = new SeriesCollection();
        public string[] MonthLabels { get; set; } = Array.Empty<string>();
        public Func<double, string> YFormatter { get; set; } = value => value.ToString("N0") + " DH";

        public SeriesCollection StatusSeries { get; set; } = new SeriesCollection();
        public SeriesCollection TopCarsSeries { get; set; } = new SeriesCollection();
        public string[] TopCarLabels { get; set; } = Array.Empty<string>();
        public SeriesCollection BrandSeries { get; set; } = new SeriesCollection();

        public StatisticsView()
        {
            InitializeComponent();
            _dbHelper = new DatabaseHelper();
            DataContext = this;
            Loaded += StatisticsView_Loaded;
        }

        private async void StatisticsView_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadAllStats();
        }

        private void DateRange_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (DateRangeCombo?.SelectedIndex >= 0)
            {
                _selectedDays = DateRangeCombo.SelectedIndex switch
                {
                    0 => 7,      // Last 7 Days
                    1 => 30,     // Last 30 Days
                    2 => 180,    // Last 6 Months
                    3 => 365,    // This Year
                    4 => 9999,   // All Time
                    _ => 30
                };
                _ = LoadAllStats();
            }
        }

        private async void Refresh_Click(object sender, RoutedEventArgs e)
        {
            await LoadAllStats();
        }

        private async System.Threading.Tasks.Task LoadAllStats()
        {
            try
            {
                await LoadKPIs();
                await LoadRevenueChart();
                await LoadStatusChart();
                await LoadTopCarsChart();
                await LoadBrandChart();

                // Refresh UI Bindings
                DataContext = null;
                DataContext = this;
            }
            catch (Exception ex)
            {
                // Log error silently
                System.Diagnostics.Debug.WriteLine($"Stats error: {ex.Message}");
            }
        }

        private async System.Threading.Tasks.Task LoadKPIs()
        {
            try
            {
                // Total Revenue
                string revenueQuery = $@"
                    SELECT ISNULL(SUM(c.PricePerDay * (DATEDIFF(day, r.StartDate, r.EndDate) + 1)), 0) as Total
                    FROM Reservations r
                    JOIN Cars c ON r.CarId = c.Id
                    WHERE r.StartDate >= DATEADD(day, -{_selectedDays}, GETDATE())";
                var revResult = await _dbHelper.ExecuteScalarAsync(revenueQuery);
                TxtTotalRevenue.Text = $"{Convert.ToDecimal(revResult ?? 0):N0} DH";

                // Average Rental Duration
                string avgQuery = $@"
                    SELECT ISNULL(AVG(DATEDIFF(day, StartDate, EndDate) + 1), 0) as AvgDays
                    FROM Reservations
                    WHERE StartDate >= DATEADD(day, -{_selectedDays}, GETDATE())";
                var avgResult = await _dbHelper.ExecuteScalarAsync(avgQuery);
                TxtAvgDuration.Text = $"{Convert.ToInt32(avgResult ?? 0)} days";

                // Top Brand
                string brandQuery = $@"
                    SELECT TOP 1 c.Brand
                    FROM Reservations r
                    JOIN Cars c ON r.CarId = c.Id
                    WHERE r.StartDate >= DATEADD(day, -{_selectedDays}, GETDATE())
                    GROUP BY c.Brand
                    ORDER BY COUNT(*) DESC";
                var brandResult = await _dbHelper.ExecuteScalarAsync(brandQuery);
                TxtTopBrand.Text = brandResult?.ToString() ?? "N/A";

                // Total Rentals
                string rentalsQuery = $@"
                    SELECT COUNT(*) FROM Reservations
                    WHERE StartDate >= DATEADD(day, -{_selectedDays}, GETDATE())";
                var rentalsResult = await _dbHelper.ExecuteScalarAsync(rentalsQuery);
                TxtTotalRentals.Text = Convert.ToInt32(rentalsResult ?? 0).ToString("N0");
            }
            catch
            {
                TxtTotalRevenue.Text = "0 DH";
                TxtAvgDuration.Text = "0 days";
                TxtTopBrand.Text = "N/A";
                TxtTotalRentals.Text = "0";
            }
        }

        private async System.Threading.Tasks.Task LoadRevenueChart()
        {
            var revenueValues = new ChartValues<double>();
            var monthLabels = new List<string>();

            string revQuery = $@"
                SELECT DATENAME(month, r.StartDate) as MonthName, MONTH(r.StartDate) as MonthNum, 
                       SUM(c.PricePerDay * (DATEDIFF(day, r.StartDate, r.EndDate) + 1)) as TotalRevenue
                FROM Reservations r
                JOIN Cars c ON r.CarId = c.Id
                WHERE r.StartDate >= DATEADD(day, -{_selectedDays}, GETDATE())
                GROUP BY DATENAME(month, r.StartDate), MONTH(r.StartDate)
                ORDER BY MONTH(r.StartDate)";

            DataTable dtRev = await _dbHelper.ExecuteQueryAsync(revQuery);
            foreach (DataRow row in dtRev.Rows)
            {
                string monthName = row["MonthName"]?.ToString() ?? "";
                monthLabels.Add(monthName.Length >= 3 ? monthName.Substring(0, 3) : monthName);
                revenueValues.Add(Convert.ToDouble(row["TotalRevenue"]));
            }

            if (dtRev.Rows.Count == 0)
            {
                monthLabels.AddRange(new[] { "Jan", "Feb", "Mar" });
                revenueValues.AddRange(new double[] { 0, 0, 0 });
            }

            RevenueSeries = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Revenue",
                    Values = revenueValues,
                    PointGeometry = DefaultGeometries.Circle,
                    PointGeometrySize = 10,
                    Stroke = new SolidColorBrush(Color.FromRgb(0x3B, 0x82, 0xF6)), // Primary Blue
                    Fill = new SolidColorBrush(Color.FromArgb(0x30, 0x3B, 0x82, 0xF6)),
                    LineSmoothness = 0.8
                }
            };
            MonthLabels = monthLabels.ToArray();
        }

        private async System.Threading.Tasks.Task LoadStatusChart()
        {
            var statusSeries = new SeriesCollection();
            var colors = new Dictionary<string, Brush>
            {
                { "Available", new SolidColorBrush(Color.FromRgb(0x10, 0xB9, 0x81)) }, // Emerald Green
                { "Rented", new SolidColorBrush(Color.FromRgb(0xF5, 0x9E, 0x0B)) },    // Amber
                { "Maintenance", new SolidColorBrush(Color.FromRgb(0xEF, 0x44, 0x44)) } // Red
            };

            string statusQuery = "SELECT Status, COUNT(*) as Count FROM Cars GROUP BY Status";
            DataTable dtStatus = await _dbHelper.ExecuteQueryAsync(statusQuery);

            foreach (DataRow row in dtStatus.Rows)
            {
                string status = row["Status"].ToString() ?? "";
                statusSeries.Add(new PieSeries
                {
                    Title = status,
                    Values = new ChartValues<double> { Convert.ToDouble(row["Count"]) },
                    DataLabels = true,
                    Fill = colors.ContainsKey(status) ? colors[status] : Brushes.Gray
                });
            }
            StatusSeries = statusSeries;
        }

        private async System.Threading.Tasks.Task LoadTopCarsChart()
        {
            var topCarValues = new ChartValues<double>();
            var topCarLabels = new List<string>();

            string topQuery = $@"
                SELECT TOP 5 c.Brand + ' ' + c.Model as CarName, COUNT(r.Id) as Rentals
                FROM Reservations r 
                JOIN Cars c ON r.CarId = c.Id 
                WHERE r.StartDate >= DATEADD(day, -{_selectedDays}, GETDATE())
                GROUP BY c.Brand, c.Model 
                ORDER BY Rentals DESC";

            DataTable dtTop = await _dbHelper.ExecuteQueryAsync(topQuery);
            foreach (DataRow row in dtTop.Rows)
            {
                topCarLabels.Add(row["CarName"].ToString() ?? "");
                topCarValues.Add(Convert.ToDouble(row["Rentals"]));
            }

            if (dtTop.Rows.Count == 0)
            {
                topCarLabels.Add("No Rentals Yet");
                topCarValues.Add(0);
            }

            TopCarsSeries = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title = "Rentals",
                    Values = topCarValues,
                    Fill = new SolidColorBrush(Color.FromRgb(0x10, 0xB9, 0x81)) // Emerald Green
                }
            };
            TopCarLabels = topCarLabels.ToArray();
        }

        private async System.Threading.Tasks.Task LoadBrandChart()
        {
            var brandSeries = new SeriesCollection();
            // Unified brand color palette - professional, cohesive colors
            var brandColors = new[] {
                Color.FromRgb(0x3B, 0x82, 0xF6), // Primary Blue
                Color.FromRgb(0x10, 0xB9, 0x81), // Emerald Green  
                Color.FromRgb(0xF5, 0x9E, 0x0B), // Amber
                Color.FromRgb(0xEC, 0x48, 0x99), // Pink
                Color.FromRgb(0x8B, 0x5C, 0xF6), // Purple
                Color.FromRgb(0x06, 0xB6, 0xD4)  // Cyan
            };

            string brandQuery = $@"
                SELECT c.Brand, COUNT(r.Id) as Rentals
                FROM Reservations r 
                JOIN Cars c ON r.CarId = c.Id 
                WHERE r.StartDate >= DATEADD(day, -{_selectedDays}, GETDATE())
                GROUP BY c.Brand 
                ORDER BY Rentals DESC";

            DataTable dtBrand = await _dbHelper.ExecuteQueryAsync(brandQuery);
            int colorIndex = 0;
            foreach (DataRow row in dtBrand.Rows)
            {
                brandSeries.Add(new PieSeries
                {
                    Title = row["Brand"].ToString() ?? "",
                    Values = new ChartValues<double> { Convert.ToDouble(row["Rentals"]) },
                    DataLabels = true,
                    Fill = new SolidColorBrush(brandColors[colorIndex % brandColors.Length])
                });
                colorIndex++;
            }

            if (dtBrand.Rows.Count == 0)
            {
                brandSeries.Add(new PieSeries
                {
                    Title = "No Data",
                    Values = new ChartValues<double> { 1 },
                    Fill = Brushes.Gray
                });
            }

            BrandSeries = brandSeries;
        }
    }
}
