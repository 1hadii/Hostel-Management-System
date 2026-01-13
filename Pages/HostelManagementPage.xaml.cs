using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using HostelManagementSystem.Models;
using HostelManagementSystem.Services;

namespace HostelManagementSystem.Pages
{
    public partial class HostelManagementPage : Page
    {
        private ObservableCollection<Hostel> hostels = new();

        public HostelManagementPage()
        {
            InitializeComponent();
            LoadHostels();
        }

        private void LoadHostels()
        {
            var hostelList = DatabaseConnection.GetAllHostels();
            hostels = new ObservableCollection<Hostel>(hostelList);
            HostelsDataGrid.ItemsSource = hostels;
            
            if (WardenComboBox.Items.Count > 0)
            {
                WardenComboBox.SelectedIndex = 0;
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateForm())
            {
                var hostel = new Hostel
                {
                    Name = HostelNameTextBox.Text,
                    Location = LocationTextBox.Text,
                    Warden = ((ComboBoxItem)WardenComboBox.SelectedItem)?.Content.ToString() ?? ""
                };

                var result = DatabaseConnection.AddHostel(hostel);
                
                if (result.success)
                {
                    LoadHostels();
                    ClearForm();
                    MessageBox.Show(result.message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show(result.message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (HostelsDataGrid.SelectedItem is Hostel selectedHostel && ValidateForm())
            {
                selectedHostel.Name = HostelNameTextBox.Text;
                selectedHostel.Location = LocationTextBox.Text;
                selectedHostel.Warden = ((ComboBoxItem)WardenComboBox.SelectedItem)?.Content.ToString() ?? "";

                var result = DatabaseConnection.UpdateHostel(selectedHostel);
                
                if (result.success)
                {
                    LoadHostels();
                    ClearForm();
                    MessageBox.Show(result.message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show(result.message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a hostel to edit.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (HostelsDataGrid.SelectedItem is Hostel selectedHostel)
            {
                var confirmResult = MessageBox.Show($"Are you sure you want to delete {selectedHostel.Name}?", 
                                           "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (confirmResult == MessageBoxResult.Yes)
                {
                    var result = DatabaseConnection.DeleteHostel(selectedHostel.Id);
                    
                    if (result.success)
                    {
                        LoadHostels();
                        ClearForm();
                        MessageBox.Show(result.message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show(result.message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a hostel to delete.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        private void HostelsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (HostelsDataGrid.SelectedItem is Hostel selectedHostel)
            {
                HostelNameTextBox.Text = selectedHostel.Name;
                LocationTextBox.Text = selectedHostel.Location;

                // Set warden combobox
                for (int i = 0; i < WardenComboBox.Items.Count; i++)
                {
                    if (((ComboBoxItem)WardenComboBox.Items[i]).Content.ToString() == selectedHostel.Warden)
                    {
                        WardenComboBox.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(HostelNameTextBox.Text))
            {
                MessageBox.Show("Please enter hostel name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(LocationTextBox.Text))
            {
                MessageBox.Show("Please enter location.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (WardenComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a warden.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            HostelNameTextBox.Text = "";
            LocationTextBox.Text = "";
            WardenComboBox.SelectedIndex = 0;
            HostelsDataGrid.SelectedItem = null;
        }
    }
}
