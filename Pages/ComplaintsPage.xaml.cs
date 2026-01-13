using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using HostelManagementSystem.Models;
using HostelManagementSystem.Services;

namespace HostelManagementSystem.Pages
{
    public partial class ComplaintsPage : Page
    {
        private ObservableCollection<Complaint> complaints = new();
        private ObservableCollection<Student> students = new();

        public ComplaintsPage()
        {
            InitializeComponent();
            LoadStudents();
            LoadComplaints();
            
            // Add event handler for status changes
            StatusComboBox.SelectionChanged += StatusComboBox_StatusChanged;
        }

        private void LoadStudents()
        {
            students = new ObservableCollection<Student>(DatabaseConnection.GetAllStudents());
            StudentComboBox.ItemsSource = students;
            StudentComboBox.DisplayMemberPath = "Name";
            StudentComboBox.SelectedValuePath = "Id";
            
            if (students.Count > 0)
                StudentComboBox.SelectedIndex = 0;
        }

        private void LoadComplaints()
        {
            var complaintsList = DatabaseConnection.GetAllComplaints();
            complaints.Clear();
            foreach (var complaint in complaintsList)
            {
                complaints.Add(complaint);
            }

            ComplaintsDataGrid.ItemsSource = complaints;
            StatusComboBox.SelectedIndex = 0;
            DateSubmittedPicker.SelectedDate = DateTime.Now;
            ResolvedDatePicker.SelectedDate = null;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateForm())
            {
                var selectedStudent = (Student)StudentComboBox.SelectedItem;
                var complaint = new Complaint
                {
                    StudentId = selectedStudent.Id,
                    StudentName = selectedStudent.Name,
                    Description = DescriptionTextBox.Text,
                    Status = ((ComboBoxItem)StatusComboBox.SelectedItem)?.Content.ToString() ?? "",
                    DateSubmitted = DateSubmittedPicker.SelectedDate ?? DateTime.Now
                };

                var (success, message) = DatabaseConnection.AddComplaint(complaint);
                
                if (success)
                {
                    LoadComplaints();
                    ClearForm();
                }
                
                MessageBox.Show(message, success ? "Success" : "Error", 
                    MessageBoxButton.OK, success ? MessageBoxImage.Information : MessageBoxImage.Error);
            }
        }

        private void UpdateStatusButton_Click(object sender, RoutedEventArgs e)
        {
            if (ComplaintsDataGrid.SelectedItem is Complaint selectedComplaint && ValidateForm())
            {
                var selectedStudent = (Student)StudentComboBox.SelectedItem;
                var selectedStatus = ((ComboBoxItem)StatusComboBox.SelectedItem)?.Content.ToString() ?? "";
                
                selectedComplaint.StudentId = selectedStudent.Id;
                selectedComplaint.StudentName = selectedStudent.Name;
                selectedComplaint.Description = DescriptionTextBox.Text;
                selectedComplaint.Status = selectedStatus;
                selectedComplaint.DateSubmitted = DateSubmittedPicker.SelectedDate ?? DateTime.Now;
                
                // Set ResolvedDate if status is Resolved
                if (selectedStatus == "Resolved")
                {
                    selectedComplaint.ResolvedDate = ResolvedDatePicker.SelectedDate ?? DateTime.Now;
                }
                else
                {
                    selectedComplaint.ResolvedDate = null;
                }

                var (success, message) = DatabaseConnection.UpdateComplaint(selectedComplaint);
                
                if (success)
                {
                    LoadComplaints();
                    ClearForm();
                }
                
                MessageBox.Show(message, success ? "Success" : "Error", 
                    MessageBoxButton.OK, success ? MessageBoxImage.Information : MessageBoxImage.Error);
            }
            else
            {
                MessageBox.Show("Please select a complaint to update.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (ComplaintsDataGrid.SelectedItem is Complaint selectedComplaint && ValidateForm())
            {
                var selectedStudent = (Student)StudentComboBox.SelectedItem;
                var selectedStatus = ((ComboBoxItem)StatusComboBox.SelectedItem)?.Content.ToString() ?? "";
                
                selectedComplaint.StudentId = selectedStudent.Id;
                selectedComplaint.StudentName = selectedStudent.Name;
                selectedComplaint.Description = DescriptionTextBox.Text;
                selectedComplaint.Status = selectedStatus;
                selectedComplaint.DateSubmitted = DateSubmittedPicker.SelectedDate ?? DateTime.Now;
                
                // Set ResolvedDate if status is Resolved
                if (selectedStatus == "Resolved")
                {
                    selectedComplaint.ResolvedDate = ResolvedDatePicker.SelectedDate ?? DateTime.Now;
                }
                else
                {
                    selectedComplaint.ResolvedDate = null;
                }

                var (success, message) = DatabaseConnection.UpdateComplaint(selectedComplaint);
                
                if (success)
                {
                    LoadComplaints();
                    ClearForm();
                }
                
                MessageBox.Show(message, success ? "Success" : "Error", 
                    MessageBoxButton.OK, success ? MessageBoxImage.Information : MessageBoxImage.Error);
            }
            else
            {
                MessageBox.Show("Please select a complaint to edit.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (ComplaintsDataGrid.SelectedItem is Complaint selectedComplaint)
            {
                var result = MessageBox.Show($"Are you sure you want to delete the complaint from {selectedComplaint.StudentName}?", 
                                           "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    var (success, message) = DatabaseConnection.DeleteComplaint(selectedComplaint.Id);
                    
                    if (success)
                    {
                        LoadComplaints();
                        ClearForm();
                    }
                    
                    MessageBox.Show(message, success ? "Success" : "Error", 
                        MessageBoxButton.OK, success ? MessageBoxImage.Information : MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a complaint to delete.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (complaints == null || ComplaintsDataGrid == null)
                return;

            var selectedItem = (ComboBoxItem)SortComboBox.SelectedItem;
            if (selectedItem == null)
                return;

            var filter = selectedItem.Content.ToString();

            switch (filter)
            {
                case "Pending Only":
                    ComplaintsDataGrid.ItemsSource = complaints.Where(c => c.Status == "Pending").ToList();
                    break;
                case "In Progress Only":
                    ComplaintsDataGrid.ItemsSource = complaints.Where(c => c.Status == "In Progress").ToList();
                    break;
                case "Resolved Only":
                    ComplaintsDataGrid.ItemsSource = complaints.Where(c => c.Status == "Resolved").ToList();
                    break;
                default: // All Records
                    ComplaintsDataGrid.ItemsSource = complaints;
                    break;
            }
        }

        private void ComplaintsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ComplaintsDataGrid.SelectedItem is Complaint selectedComplaint)
            {
                // Set student combobox by StudentId
                var student = students.FirstOrDefault(s => s.Id == selectedComplaint.StudentId);
                if (student != null)
                {
                    StudentComboBox.SelectedItem = student;
                }

                DescriptionTextBox.Text = selectedComplaint.Description;

                // Set status combobox
                for (int i = 0; i < StatusComboBox.Items.Count; i++)
                {
                    if (((ComboBoxItem)StatusComboBox.Items[i]).Content.ToString() == selectedComplaint.Status)
                    {
                        StatusComboBox.SelectedIndex = i;
                        break;
                    }
                }

                DateSubmittedPicker.SelectedDate = selectedComplaint.DateSubmitted;
                ResolvedDatePicker.SelectedDate = selectedComplaint.ResolvedDate;
            }
        }

        private void StatusComboBox_StatusChanged(object sender, SelectionChangedEventArgs e)
        {
            if (StatusComboBox.SelectedItem == null)
                return;

            var selectedStatus = ((ComboBoxItem)StatusComboBox.SelectedItem)?.Content.ToString();
            
            // Enable ResolvedDatePicker only when status is "Resolved"
            if (selectedStatus == "Resolved")
            {
                ResolvedDatePicker.IsEnabled = true;
                if (!ResolvedDatePicker.SelectedDate.HasValue)
                {
                    ResolvedDatePicker.SelectedDate = DateTime.Now;
                }
            }
            else
            {
                ResolvedDatePicker.IsEnabled = false;
                ResolvedDatePicker.SelectedDate = null;
            }
        }

        private bool ValidateForm()
        {
            if (StudentComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a student.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(DescriptionTextBox.Text))
            {
                MessageBox.Show("Please enter complaint description.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (StatusComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select status.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!DateSubmittedPicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Please select date submitted.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            StudentComboBox.SelectedIndex = 0;
            DescriptionTextBox.Text = "";
            StatusComboBox.SelectedIndex = 0;
            DateSubmittedPicker.SelectedDate = DateTime.Now;
            ResolvedDatePicker.SelectedDate = null;
            ResolvedDatePicker.IsEnabled = false;
            ComplaintsDataGrid.SelectedItem = null;
        }
    }
}
