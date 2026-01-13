using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using HostelManagementSystem.Models;
using HostelManagementSystem.Services;

namespace HostelManagementSystem.Pages
{
    public partial class StaffManagementPage : Page
    {
        private ObservableCollection<Staff> staffMembers = new();

        public StaffManagementPage()
        {
            InitializeComponent();
            LoadStaff();
        }

        private void LoadStaff()
        {
            var staffList = DatabaseConnection.GetAllStaff();
            staffMembers.Clear();
            foreach (var staff in staffList)
            {
                staffMembers.Add(staff);
            }

            StaffDataGrid.ItemsSource = staffMembers;
            RoleComboBox.SelectedIndex = 0;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateForm())
            {
                var staff = new Staff
                {
                    Name = NameTextBox.Text,
                    Role = ((ComboBoxItem)RoleComboBox.SelectedItem)?.Content.ToString() ?? "",
                    Contact = ContactTextBox.Text
                };

                var (success, message) = DatabaseConnection.AddStaff(staff);
                
                if (success)
                {
                    LoadStaff();
                    ClearForm();
                }
                
                MessageBox.Show(message, success ? "Success" : "Error", 
                    MessageBoxButton.OK, success ? MessageBoxImage.Information : MessageBoxImage.Error);
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (StaffDataGrid.SelectedItem is Staff selectedStaff && ValidateForm())
            {
                selectedStaff.Name = NameTextBox.Text;
                selectedStaff.Role = ((ComboBoxItem)RoleComboBox.SelectedItem)?.Content.ToString() ?? "";
                selectedStaff.Contact = ContactTextBox.Text;

                var (success, message) = DatabaseConnection.UpdateStaff(selectedStaff);
                
                if (success)
                {
                    LoadStaff();
                    ClearForm();
                }
                
                MessageBox.Show(message, success ? "Success" : "Error", 
                    MessageBoxButton.OK, success ? MessageBoxImage.Information : MessageBoxImage.Error);
            }
            else
            {
                MessageBox.Show("Please select a staff member to edit.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (StaffDataGrid.SelectedItem is Staff selectedStaff)
            {
                var result = MessageBox.Show($"Are you sure you want to delete {selectedStaff.Name}?", 
                                           "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    var (success, message) = DatabaseConnection.DeleteStaff(selectedStaff.Id);
                    
                    if (success)
                    {
                        LoadStaff();
                        ClearForm();
                    }
                    
                    MessageBox.Show(message, success ? "Success" : "Error", 
                        MessageBoxButton.OK, success ? MessageBoxImage.Information : MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a staff member to delete.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        private void StaffDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (StaffDataGrid.SelectedItem is Staff selectedStaff)
            {
                NameTextBox.Text = selectedStaff.Name;
                ContactTextBox.Text = selectedStaff.Contact;

                // Set role combobox
                for (int i = 0; i < RoleComboBox.Items.Count; i++)
                {
                    if (((ComboBoxItem)RoleComboBox.Items[i]).Content.ToString() == selectedStaff.Role)
                    {
                        RoleComboBox.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Please enter staff name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (RoleComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a role.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(ContactTextBox.Text))
            {
                MessageBox.Show("Please enter contact number.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            NameTextBox.Text = "";
            RoleComboBox.SelectedIndex = 0;
            ContactTextBox.Text = "";
            StaffDataGrid.SelectedItem = null;
        }
    }
}
