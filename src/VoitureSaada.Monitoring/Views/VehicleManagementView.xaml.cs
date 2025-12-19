using System;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.Win32;
using VoitureSaada.Monitoring.Services;
using VoitureSaada.Monitoring.Models;

namespace VoitureSaada.Monitoring.Views
{
    public partial class VehicleManagementView : UserControl
    {
        private readonly DatabaseHelper _dbHelper;
        private int? _editingCarId = null;
        private List<Car>? _allCarsData = null;

        public VehicleManagementView()
        {
            InitializeComponent();
            _dbHelper = new DatabaseHelper();
            Loaded += VehicleManagementView_Loaded;
        }

        private async void VehicleManagementView_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadData();
            await LoadCollections();
        }

        private async System.Threading.Tasks.Task LoadData()
        {
            // Join to get Collection Name
            string query = @"
                SELECT c.Id, c.Brand, c.Model, c.PricePerDay, c.Status, c.CollectionId, col.Name as CollectionName, c.ImagePath 
                FROM Cars c
                LEFT JOIN Collections col ON c.CollectionId = col.Id";
            
            DataTable dt = await _dbHelper.ExecuteQueryAsync(query);
            _allCarsData = new List<Car>();

            foreach (DataRow row in dt.Rows)
            {
                _allCarsData.Add(new Car
                {
                    Id = Convert.ToInt32(row["Id"]),
                    Brand = row["Brand"].ToString() ?? "",
                    Model = row["Model"].ToString() ?? "",
                    PricePerDay = Convert.ToDecimal(row["PricePerDay"]),
                    Status = row["Status"].ToString() ?? "Available",
                    CollectionId = row["CollectionId"] == DBNull.Value ? null : (int?)row["CollectionId"],
                    CollectionName = row["CollectionName"].ToString(),
                    ImagePath = row["ImagePath"].ToString()
                });
            }

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (_allCarsData == null) return;

            string searchText = SearchBox?.Text?.ToLower() ?? "";
            string statusFilter = (StatusFilter?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "All Status";

            var filtered = _allCarsData.Where(c => 
            {
                bool matchesSearch = string.IsNullOrEmpty(searchText) || 
                                   c.Brand.ToLower().Contains(searchText) || 
                                   c.Model.ToLower().Contains(searchText);
                
                bool matchesStatus = statusFilter == "All Status" || c.Status == statusFilter;

                return matchesSearch && matchesStatus;
            }).ToList();

            CarsList.ItemsSource = filtered;
            UpdateResultCount(filtered.Count);
        }

        private void UpdateResultCount(int count)
        {
            if (ResultCount != null)
            {
                ResultCount.Text = count == 1 ? "1 vehicle" : $"{count} vehicles";
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void StatusFilter_Changed(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private async System.Threading.Tasks.Task LoadCollections()
        {
            DataTable dt = await _dbHelper.ExecuteQueryAsync("SELECT Id, Name FROM Collections");
            ComboCollection.ItemsSource = dt.DefaultView;
            ComboCollection.DisplayMemberPath = "Name";
            ComboCollection.SelectedValuePath = "Id";
        }

        private void AddCar_Click(object sender, RoutedEventArgs e)
        {
            _editingCarId = null;
            FormTitle.Text = "Add New Car";
            ClearForm();
            ShowForm(true);
        }

        private void EditCar_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int carId)
            {
                _editingCarId = carId;
                FormTitle.Text = "Edit Car";
                LoadCarDetails(carId);
                ShowForm(true);
            }
        }

        private async void DeleteCar_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int carId)
            {
                var result = MessageBox.Show(
                    "Are you sure you want to delete this vehicle? This action cannot be undone.",
                    "Confirm Delete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        // Check for active reservations first
                        string checkQuery = "SELECT COUNT(*) FROM Reservations WHERE CarId = @id AND Status IN ('Pending', 'Verified')";
                        var checkResult = await _dbHelper.ExecuteScalarAsync(checkQuery, new SqlParameter[] { new SqlParameter("@id", carId) });
                        
                        if (Convert.ToInt32(checkResult) > 0)
                        {
                            MessageBox.Show("Cannot delete this vehicle as it has active reservations.", "Delete Failed", 
                                MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        string deleteQuery = "DELETE FROM Cars WHERE Id = @id";
                        await _dbHelper.ExecuteNonQueryAsync(deleteQuery, new SqlParameter[] { new SqlParameter("@id", carId) });
                        
                        MessageBox.Show("Vehicle deleted successfully.", "Success", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        
                        await LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting vehicle: {ex.Message}", "Error", 
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
        
        private async void LoadCarDetails(int carId)
        {
            string query = "SELECT * FROM Cars WHERE Id = @id";
            var param = new SqlParameter[] { new SqlParameter("@id", carId) };
            DataTable dt = await _dbHelper.ExecuteQueryAsync(query, param);
            
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                BoxBrand.Text = row["Brand"].ToString();
                BoxModel.Text = row["Model"].ToString();
                BoxPrice.Text = row["PricePerDay"].ToString();
                BoxImage.Text = row["ImagePath"].ToString();
                ComboCollection.SelectedValue = row["CollectionId"];
                
                string status = row["Status"].ToString() ?? "";
                foreach(ComboBoxItem item in ComboStatus.Items)
                {
                    if (item.Content?.ToString() == status)
                    {
                        ComboStatus.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void BrowseImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Images|*.jpg;*.png;*.jpeg";
            if (dlg.ShowDialog() == true)
            {
                BoxImage.Text = dlg.FileName;
            }
        }

        private async void SaveCar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string brand = BoxBrand.Text;
                string model = BoxModel.Text;
                
                if (string.IsNullOrWhiteSpace(brand) || string.IsNullOrWhiteSpace(model))
                {
                    MessageBox.Show("Please enter brand and model.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!decimal.TryParse(BoxPrice.Text, out decimal price))
                {
                    MessageBox.Show("Please enter a valid price.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (ComboCollection.SelectedValue == null)
                {
                    MessageBox.Show("Please select a collection.", "Validation Error", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int collectionId = (int)ComboCollection.SelectedValue;
                string status = (ComboStatus.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Available";
                string imagePath = BoxImage.Text;

                if (_editingCarId == null)
                {
                    // Insert
                    string query = @"INSERT INTO Cars (Brand, Model, PricePerDay, Status, CollectionId, ImagePath) 
                                     VALUES (@b, @m, @p, @s, @c, @i)";
                    var p = new SqlParameter[] {
                        new SqlParameter("@b", brand), new SqlParameter("@m", model), new SqlParameter("@p", price),
                        new SqlParameter("@s", status), new SqlParameter("@c", collectionId), new SqlParameter("@i", imagePath)
                    };
                    await _dbHelper.ExecuteNonQueryAsync(query, p);
                    MessageBox.Show("Vehicle added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Update
                    string query = @"UPDATE Cars SET Brand=@b, Model=@m, PricePerDay=@p, Status=@s, CollectionId=@c, ImagePath=@i 
                                     WHERE Id = @id";
                    var p = new SqlParameter[] {
                        new SqlParameter("@b", brand), new SqlParameter("@m", model), new SqlParameter("@p", price),
                        new SqlParameter("@s", status), new SqlParameter("@c", collectionId), new SqlParameter("@i", imagePath),
                        new SqlParameter("@id", _editingCarId)
                    };
                    await _dbHelper.ExecuteNonQueryAsync(query, p);
                    MessageBox.Show("Vehicle updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                ShowForm(false);
                await LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelForm_Click(object sender, RoutedEventArgs e)
        {
            ShowForm(false);
        }
        
        private async void Refresh_Click(object sender, RoutedEventArgs e)
        {
            await LoadData();
        }

        private void ShowForm(bool show)
        {
            ListModeGrid.Visibility = show ? Visibility.Collapsed : Visibility.Visible;
            FormOverlay.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ClearForm()
        {
            BoxBrand.Text = "";
            BoxModel.Text = "";
            BoxPrice.Text = "";
            BoxImage.Text = "";
            ComboCollection.SelectedIndex = -1;
            ComboStatus.SelectedIndex = 0;
        }
    }
}
