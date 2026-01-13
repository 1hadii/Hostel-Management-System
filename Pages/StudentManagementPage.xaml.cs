using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using HostelManagementSystem.Models;
using HostelManagementSystem.Services;

namespace HostelManagementSystem.Pages
{
    public partial class StudentManagementPage : Page
    {
        private ObservableCollection<Student> allStudents = new(); // All students from database
        private ObservableCollection<Student> filteredStudents = new(); // Filtered students for display

        public StudentManagementPage()
        {
            InitializeComponent();
            InitializeData();
        }

        private void InitializeData()
        {
            // Load all students from database once
            LoadStudents();
            
            // Load available rooms
            LoadAvailableRooms();
            
            // Set default values
            GenderComboBox.SelectedIndex = 0;
            AdmissionDatePicker.SelectedDate = DateTime.Now;
        }

        private void LoadAvailableRooms()
        {
            var availableRooms = DatabaseConnection.GetAvailableRooms();
            RoomComboBox.ItemsSource = availableRooms;
            if (availableRooms.Count > 0)
            {
                RoomComboBox.SelectedIndex = 0;
            }
        }

        private void LoadStudents()
        {
            allStudents.Clear();
            var studentsFromDb = DatabaseConnection.GetAllStudents();
            
            foreach (var student in studentsFromDb)
            {
                allStudents.Add(student);
            }
            
            // Bind filtered collection to DataGrid
            StudentsDataGrid.ItemsSource = filteredStudents;
            
            // Initially show all students
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string searchText = SearchTextBox?.Text?.Trim().ToLower() ?? "";
            
            filteredStudents.Clear();
            
            if (string.IsNullOrWhiteSpace(searchText))
            {
                // No search text - show all students
                foreach (var student in allStudents)
                {
                    filteredStudents.Add(student);
                }
            }
            else
            {
                // Filter students based on search text
                var filtered = allStudents.Where(s =>
                    s.Id.ToString().Equals(searchText, StringComparison.OrdinalIgnoreCase) || // Exact ID match
                    s.Name.ToLower().StartsWith(searchText) ||                                 // Name starts with
                    s.Contact.ToLower().StartsWith(searchText) ||                              // Contact starts with
                    s.AssignedRoom.ToLower().StartsWith(searchText) ||                         // Room starts with
                    (s.Address?.ToLower().StartsWith(searchText) ?? false) ||                  // Address starts with
                    s.Gender.ToLower().StartsWith(searchText)                                  // Gender starts with
                );
                
                foreach (var student in filtered)
                {
                    filteredStudents.Add(student);
                }
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateForm())
            {
                var student = new Student
                {
                    Name = NameTextBox.Text,
                    DateOfBirth = DOBDatePicker.SelectedDate ?? DateTime.Now,
                    Gender = ((ComboBoxItem)GenderComboBox.SelectedItem)?.Content.ToString() ?? "",
                    Contact = ContactTextBox.Text,
                    Address = AddressTextBox.Text,
                    AdmissionDate = AdmissionDatePicker.SelectedDate ?? DateTime.Now,
                    AssignedRoom = (RoomComboBox.SelectedItem as Room)?.RoomNo ?? ""
                };

                var (success, message) = DatabaseConnection.AddStudent(student);
                
                if (success)
                {
                    MessageBox.Show(message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadStudents();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (StudentsDataGrid.SelectedItem is Student selectedStudent && ValidateForm())
            {
                selectedStudent.Name = NameTextBox.Text;
                selectedStudent.DateOfBirth = DOBDatePicker.SelectedDate ?? DateTime.Now;
                selectedStudent.Gender = ((ComboBoxItem)GenderComboBox.SelectedItem)?.Content.ToString() ?? "";
                selectedStudent.Contact = ContactTextBox.Text;
                selectedStudent.Address = AddressTextBox.Text;
                selectedStudent.AdmissionDate = AdmissionDatePicker.SelectedDate ?? DateTime.Now;
                selectedStudent.AssignedRoom = (RoomComboBox.SelectedItem as Room)?.RoomNo ?? "";

                var (success, message) = DatabaseConnection.UpdateStudent(selectedStudent);
                
                if (success)
                {
                    MessageBox.Show(message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadStudents();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a student to edit.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (StudentsDataGrid.SelectedItem is Student selectedStudent)
            {
                var result = MessageBox.Show($"Are you sure you want to delete {selectedStudent.Name}?", 
                                           "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    var (success, message) = DatabaseConnection.DeleteStudent(selectedStudent.Id);
                    
                    if (success)
                    {
                        MessageBox.Show(message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadStudents();
                        ClearForm();
                    }
                    else
                    {
                        MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a student to delete.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        private void StudentsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (StudentsDataGrid.SelectedItem is Student selectedStudent)
            {
                NameTextBox.Text = selectedStudent.Name;
                DOBDatePicker.SelectedDate = selectedStudent.DateOfBirth;
                
                // Set gender combobox
                for (int i = 0; i < GenderComboBox.Items.Count; i++)
                {
                    if (((ComboBoxItem)GenderComboBox.Items[i]).Content.ToString() == selectedStudent.Gender)
                    {
                        GenderComboBox.SelectedIndex = i;
                        break;
                    }
                }

                ContactTextBox.Text = selectedStudent.Contact;
                AddressTextBox.Text = selectedStudent.Address;
                AdmissionDatePicker.SelectedDate = selectedStudent.AdmissionDate;

                // Set room combobox
                if (RoomComboBox.ItemsSource != null)
                {
                    foreach (Room room in RoomComboBox.ItemsSource)
                    {
                        if (room.RoomNo == selectedStudent.AssignedRoom)
                        {
                            RoomComboBox.SelectedItem = room;
                            break;
                        }
                    }
                }
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Please enter student name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!DOBDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Please select date of birth.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (GenderComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select gender.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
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
            DOBDatePicker.SelectedDate = null;
            GenderComboBox.SelectedIndex = 0;
            ContactTextBox.Text = "";
            AddressTextBox.Text = "";
            AdmissionDatePicker.SelectedDate = DateTime.Now;
            RoomComboBox.SelectedItem = null;
            StudentsDataGrid.SelectedItem = null;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Apply filter instantly - no database call!
            ApplyFilter();
        }

        private void ClearSearchButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = "";
            // ApplyFilter() will be called automatically by TextChanged event
        }
    }
}
