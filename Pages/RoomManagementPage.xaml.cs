using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using HostelManagementSystem.Models;
using HostelManagementSystem.Services;

namespace HostelManagementSystem.Pages
{
    public partial class RoomManagementPage : Page
    {
        private ObservableCollection<Room> rooms = new();

        public RoomManagementPage()
        {
            InitializeComponent();
            LoadRooms();
        }

        private void LoadRooms()
        {
            var roomsList = DatabaseConnection.GetAllRooms();
            rooms.Clear();
            foreach (var room in roomsList)
            {
                rooms.Add(room);
            }

            RoomsDataGrid.ItemsSource = rooms;
            StatusComboBox.SelectedIndex = 0;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateForm())
            {
                var room = new Room
                {
                    RoomNo = RoomNoTextBox.Text,
                    Capacity = int.Parse(CapacityTextBox.Text),
                    Status = ((ComboBoxItem)StatusComboBox.SelectedItem)?.Content.ToString() ?? ""
                };

                var (success, message) = DatabaseConnection.AddRoom(room);
                
                if (success)
                {
                    LoadRooms();
                    ClearForm();
                }
                
                MessageBox.Show(message, success ? "Success" : "Error", 
                    MessageBoxButton.OK, success ? MessageBoxImage.Information : MessageBoxImage.Error);
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (RoomsDataGrid.SelectedItem is Room selectedRoom && ValidateForm())
            {
                selectedRoom.RoomNo = RoomNoTextBox.Text;
                selectedRoom.Capacity = int.Parse(CapacityTextBox.Text);
                selectedRoom.Status = ((ComboBoxItem)StatusComboBox.SelectedItem)?.Content.ToString() ?? "";

                var (success, message) = DatabaseConnection.UpdateRoom(selectedRoom);
                
                if (success)
                {
                    LoadRooms();
                    ClearForm();
                }
                
                MessageBox.Show(message, success ? "Success" : "Error", 
                    MessageBoxButton.OK, success ? MessageBoxImage.Information : MessageBoxImage.Error);
            }
            else
            {
                MessageBox.Show("Please select a room to edit.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (RoomsDataGrid.SelectedItem is Room selectedRoom)
            {
                var result = MessageBox.Show($"Are you sure you want to delete {selectedRoom.RoomNo}?", 
                                           "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    var (success, message) = DatabaseConnection.DeleteRoom(selectedRoom.Id);
                    
                    if (success)
                    {
                        LoadRooms();
                        ClearForm();
                    }
                    
                    MessageBox.Show(message, success ? "Success" : "Error", 
                        MessageBoxButton.OK, success ? MessageBoxImage.Information : MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a room to delete.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void AssignButton_Click(object sender, RoutedEventArgs e)
        {
            if (RoomsDataGrid.SelectedItem is Room selectedRoom)
            {
                if (selectedRoom.Status == "Available")
                {
                    MessageBox.Show($"Room assignment functionality for {selectedRoom.RoomNo} will be implemented.\n" +
                                  "This would show a dialog to select and assign a student to this room.", 
                                  "Assign Student", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Selected room is not available for assignment.", 
                                  "Room Not Available", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please select a room to assign.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void CheckAvailabilityButton_Click(object sender, RoutedEventArgs e)
        {
            var availableRooms = rooms.Where(r => r.Status == "Available").ToList();
            var occupiedRooms = rooms.Where(r => r.Status == "Occupied").ToList();
            var maintenanceRooms = rooms.Where(r => r.Status == "Under Maintenance").ToList();

            string message = $"Room Availability Report:\n\n" +
                           $"Available Rooms: {availableRooms.Count}\n" +
                           $"Occupied Rooms: {occupiedRooms.Count}\n" +
                           $"Under Maintenance: {maintenanceRooms.Count}\n\n" +
                           $"Available Rooms:\n";

            foreach (var room in availableRooms)
            {
                message += $"- {room.RoomNo} (Capacity: {room.Capacity})\n";
            }

            MessageBox.Show(message, "Room Availability", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void RoomsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (RoomsDataGrid.SelectedItem is Room selectedRoom)
            {
                RoomNoTextBox.Text = selectedRoom.RoomNo;
                CapacityTextBox.Text = selectedRoom.Capacity.ToString();

                // Set status combobox
                for (int i = 0; i < StatusComboBox.Items.Count; i++)
                {
                    if (((ComboBoxItem)StatusComboBox.Items[i]).Content.ToString() == selectedRoom.Status)
                    {
                        StatusComboBox.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(RoomNoTextBox.Text))
            {
                MessageBox.Show("Please enter room number.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(CapacityTextBox.Text) || !int.TryParse(CapacityTextBox.Text, out int capacity) || capacity <= 0)
            {
                MessageBox.Show("Please enter a valid capacity (positive number).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (StatusComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select room status.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            RoomNoTextBox.Text = "";
            CapacityTextBox.Text = "";
            StatusComboBox.SelectedIndex = 0;
            RoomsDataGrid.SelectedItem = null;
        }
    }
}
