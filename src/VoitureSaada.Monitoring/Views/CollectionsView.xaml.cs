using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using VoitureSaada.Monitoring.Services;

namespace VoitureSaada.Monitoring.Views
{
    public partial class CollectionsView : UserControl
    {
        private readonly DatabaseHelper _dbHelper;
        private int? _editingId = null;

        public CollectionsView()
        {
            InitializeComponent();
            _dbHelper = new DatabaseHelper();
            LoadCollections();
        }

        private async void LoadCollections()
        {
            try
            {
                DataTable dt = await _dbHelper.ExecuteQueryAsync("SELECT * FROM Collections");
                CollectionsGrid.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading collections: " + ex.Message);
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadCollections();
        }

        private void AddCollection_Click(object sender, RoutedEventArgs e)
        {
            _editingId = null;
            FormTitle.Text = "Add New Collection";
            BoxName.Text = "";
            BoxDescription.Text = "";
            
            ListModeGrid.Opacity = 0.2;
            ListModeGrid.IsEnabled = false;
            FormOverlay.Visibility = Visibility.Visible;
        }

        private async void EditCollection_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                int id = Convert.ToInt32(btn.Tag);
                _editingId = id;
                FormTitle.Text = "Edit Collection";

                DataTable dt = await _dbHelper.ExecuteQueryAsync("SELECT * FROM Collections WHERE Id = @id", new SqlParameter[] { new SqlParameter("@id", id) });
                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    BoxName.Text = row["Name"].ToString();
                    BoxDescription.Text = row["Description"].ToString();

                    ListModeGrid.Opacity = 0.2;
                    ListModeGrid.IsEnabled = false;
                    FormOverlay.Visibility = Visibility.Visible;
                }
            }
        }

        private async void SaveCollection_Click(object sender, RoutedEventArgs e)
        {
            string name = BoxName.Text;
            string description = BoxDescription.Text;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Name is required.");
                return;
            }

            try
            {
                if (_editingId == null)
                {
                    // Insert
                    string query = "INSERT INTO Collections (Name, Description) VALUES (@n, @d)";
                    await _dbHelper.ExecuteNonQueryAsync(query, new SqlParameter[] {
                        new SqlParameter("@n", name),
                        new SqlParameter("@d", description)
                    });
                }
                else
                {
                    // Update
                    string query = "UPDATE Collections SET Name = @n, Description = @d WHERE Id = @id";
                    await _dbHelper.ExecuteNonQueryAsync(query, new SqlParameter[] {
                        new SqlParameter("@n", name),
                        new SqlParameter("@d", description),
                        new SqlParameter("@id", _editingId)
                    });
                }

                CancelForm_Click(null, null);
                LoadCollections();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving collection: " + ex.Message);
            }
        }

        private void CancelForm_Click(object sender, RoutedEventArgs e)
        {
            FormOverlay.Visibility = Visibility.Collapsed;
            ListModeGrid.Opacity = 1;
            ListModeGrid.IsEnabled = true;
        }
    }
}
