using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using HostelManagementSystem.Models;
using HostelManagementSystem.Services;

namespace HostelManagementSystem.Pages
{
    public partial class AttendancePage : Page
    {
        private ObservableCollection<Attendance> attendanceRecords = new();
        private ObservableCollection<Attendance> filteredAttendanceRecords = new();
        private ObservableCollection<string> allStudentNames = new();
        private ObservableCollection<string> filteredStudentNames = new();

        public AttendancePage()
        {
            InitializeComponent();
            LoadStudents();
            LoadAttendance();
        }

        private void LoadStudents()
        {
            try
            {
                var students = DatabaseConnection.GetAllStudents();
                
                allStudentNames.Clear();
                foreach (var student in students)
                {
                    allStudentNames.Add($"{student.Name} ({student.AssignedRoom})");
                }
                
                filteredStudentNames = new ObservableCollection<string>(allStudentNames);
                StudentComboBox.ItemsSource = filteredStudentNames;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading students: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadAttendance()
        {
            try
            {
                var allAttendance = DatabaseConnection.GetAllAttendance();
                attendanceRecords = new ObservableCollection<Attendance>(allAttendance);

                StatusComboBox.SelectedIndex = 0;
                AttendanceDatePicker.SelectedDate = DateTime.Now;

                // Show only the latest date's attendance by default
                ShowLatestAttendance();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading attendance: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowLatestAttendance()
        {
            var latestDate = attendanceRecords.Max(a => a.Date);
            filteredAttendanceRecords = new ObservableCollection<Attendance>(
                attendanceRecords.Where(a => a.Date.Date == latestDate.Date).OrderBy(a => a.StudentId)
            );
            AttendanceDataGrid.ItemsSource = filteredAttendanceRecords;
        }

        private void MarkAttendanceButton_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateForm())
            {
                try
                {
                    // Get selected text - could be from dropdown selection or typed text
                    var selectedStudentText = StudentComboBox.Text;
                    var selectedDate = AttendanceDatePicker.SelectedDate ?? DateTime.Now;
                    var selectedStatus = ((ComboBoxItem)StatusComboBox.SelectedItem)?.Content.ToString() ?? "";

                    // Extract student name from the combo box text (format: "Name (Room XXX)")
                    var nameEndIndex = selectedStudentText.IndexOf(" (");
                    if (nameEndIndex == -1)
                    {
                        MessageBox.Show("Please select a student from the dropdown.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    var studentName = selectedStudentText.Substring(0, nameEndIndex);

                    // Find the student in database
                    var allStudents = DatabaseConnection.GetAllStudents();
                    var student = allStudents.FirstOrDefault(s => s.Name.Equals(studentName, StringComparison.OrdinalIgnoreCase));

                    if (student == null)
                    {
                        MessageBox.Show("Student not found in database.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    // Mark attendance in database
                    var (success, message) = DatabaseConnection.MarkAttendance(student.Id, selectedDate, selectedStatus);

                    if (success)
                    {
                        MessageBox.Show(message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadAttendance(); // Reload to show updated data
                        ClearForm();
                    }
                    else
                    {
                        MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error marking attendance: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                // Get selected text - could be from dropdown selection or typed text
                var selectedStudentText = StudentComboBox.Text;
                var selectedDate = AttendanceDatePicker.SelectedDate ?? DateTime.Now;
                var selectedStatus = ((ComboBoxItem)StatusComboBox.SelectedItem)?.Content.ToString() ?? "";

                // Extract student name from the combo box text (format: "Name (Room XXX)")
                var nameEndIndex = selectedStudentText.IndexOf(" (");
                if (nameEndIndex == -1)
                {
                    MessageBox.Show("Please select a student from the dropdown.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var studentName = selectedStudentText.Substring(0, nameEndIndex);

                // Find the student in database
                var allStudents = DatabaseConnection.GetAllStudents();
                var student = allStudents.FirstOrDefault(s => s.Name.Equals(studentName, StringComparison.OrdinalIgnoreCase));

                if (student == null)
                {
                    MessageBox.Show("Student not found in database.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Find existing attendance record for this student on this date
                var existingAttendance = attendanceRecords.FirstOrDefault(a => 
                    a.StudentId == student.Id && a.Date.Date == selectedDate.Date);

                if (existingAttendance == null)
                {
                    MessageBox.Show($"No attendance record found for {studentName} on {selectedDate:dd/MM/yyyy}.\nUse 'Mark Attendance' to create a new record.", 
                        "Record Not Found", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Update the attendance record
                existingAttendance.Status = selectedStatus;

                var (success, message) = DatabaseConnection.UpdateAttendance(existingAttendance);

                if (success)
                {
                    MessageBox.Show(message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadAttendance();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating attendance: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (AttendanceDataGrid.SelectedItem is Attendance selectedAttendance)
            {
                var result = MessageBox.Show($"Are you sure you want to delete the attendance record for {selectedAttendance.StudentName} on {selectedAttendance.Date:dd/MM/yyyy}?", 
                                           "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var (success, message) = DatabaseConnection.DeleteAttendance(selectedAttendance.Id);

                        if (success)
                        {
                            MessageBox.Show(message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadAttendance();
                            ClearForm();
                        }
                        else
                        {
                            MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting attendance: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select an attendance record to delete.", "Selection Required", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ViewReportButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var totalRecords = attendanceRecords.Count;
                var presentRecords = attendanceRecords.Count(a => a.Status == "Present");
                var absentRecords = attendanceRecords.Count(a => a.Status == "Absent");
                var attendanceRate = totalRecords > 0 ? (double)presentRecords / totalRecords * 100 : 0;

                string message = $"Attendance Report:\n\n" +
                               $"Total Records: {totalRecords}\n" +
                               $"Present: {presentRecords}\n" +
                               $"Absent: {absentRecords}\n" +
                               $"Overall Attendance Rate: {attendanceRate:F1}%\n\n";

                // Individual student stats from database
                var allStudents = DatabaseConnection.GetAllStudents();
                message += "Individual Student Stats:\n";
                foreach (var student in allStudents)
                {
                    var studentRecords = attendanceRecords.Where(a => a.StudentId == student.Id).ToList();
                    var studentPresent = studentRecords.Count(a => a.Status == "Present");
                    var studentTotal = studentRecords.Count;
                    var studentRate = studentTotal > 0 ? (double)studentPresent / studentTotal * 100 : 0;

                    if (studentTotal > 0) // Only show students with attendance records
                    {
                        message += $"• {student.Name} (Room {student.AssignedRoom}): {studentRate:F1}% ({studentPresent}/{studentTotal})\n";
                    }
                }

                // Recent absences
                var recentAbsences = attendanceRecords
                    .Where(a => a.Status == "Absent" && a.Date >= DateTime.Now.AddDays(-7))
                    .OrderByDescending(a => a.Date)
                    .ToList();

                if (recentAbsences.Any())
                {
                    message += $"\nRecent Absences (Last 7 days):\n";
                    foreach (var absence in recentAbsences)
                    {
                        message += $"• {absence.StudentName} (Room {absence.RoomNumber}) - {absence.Date:dd/MM/yyyy}\n";
                    }
                }

                MessageBox.Show(message, "Attendance Report", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating report: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MarkAllPresentButton_Click(object sender, RoutedEventArgs e)
        {
            var today = DateTime.Now.Date;
            var result = MessageBox.Show($"Mark all students as present for today ({today:dd/MM/yyyy})?\nThis will overwrite any existing records for today.", 
                                       "Confirm Mark All Present", MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var (success, message) = DatabaseConnection.MarkAllPresentToday();

                    if (success)
                    {
                        MessageBox.Show(message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadAttendance();
                    }
                    else
                    {
                        MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error marking all present: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void AttendanceDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AttendanceDataGrid.SelectedItem is Attendance selectedAttendance)
            {
                // Set student combobox text to match format: "StudentName (RoomNumber)"
                var studentText = $"{selectedAttendance.StudentName} ({selectedAttendance.RoomNumber})";
                StudentComboBox.Text = studentText;

                AttendanceDatePicker.SelectedDate = selectedAttendance.Date;

                // Set status combobox
                for (int i = 0; i < StatusComboBox.Items.Count; i++)
                {
                    if (((ComboBoxItem)StatusComboBox.Items[i]).Content.ToString() == selectedAttendance.Status)
                    {
                        StatusComboBox.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(StudentComboBox.Text))
            {
                MessageBox.Show("Please select or enter a student name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!AttendanceDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Please select a date.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (StatusComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select attendance status.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void ViewPastAttendanceButton_Click(object sender, RoutedEventArgs e)
        {
            // Create a simple date selection dialog
            var dateWindow = new Window
            {
                Title = "Select Date",
                Width = 350,
                Height = 200,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.NoResize
            };

            var stackPanel = new StackPanel { Margin = new Thickness(20) };

            // Date Selection
            stackPanel.Children.Add(new TextBlock { Text = "Select Date:", FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 0, 5) });
            var datePicker = new DatePicker { SelectedDate = DateTime.Now.AddDays(-1), Margin = new Thickness(0, 0, 0, 20), Width = 250 };
            stackPanel.Children.Add(datePicker);

            // Buttons
            var buttonPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
            
            var viewButton = new Button 
            { 
                Content = "View Attendance", 
                Width = 120, 
                Height = 30, 
                Margin = new Thickness(5),
                Background = System.Windows.Media.Brushes.DodgerBlue,
                Foreground = System.Windows.Media.Brushes.White,
                FontWeight = FontWeights.Bold
            };
            
            var showLatestButton = new Button 
            { 
                Content = "Show Latest Only", 
                Width = 120, 
                Height = 30, 
                Margin = new Thickness(5),
                Background = System.Windows.Media.Brushes.Green,
                Foreground = System.Windows.Media.Brushes.White,
                FontWeight = FontWeights.Bold
            };

            viewButton.Click += (s, args) =>
            {
                if (datePicker.SelectedDate.HasValue)
                {
                    var selectedDate = datePicker.SelectedDate.Value.Date;

                    filteredAttendanceRecords = new ObservableCollection<Attendance>(
                        attendanceRecords.Where(a => a.Date.Date == selectedDate)
                                       .OrderBy(a => a.StudentId)
                    );
                    
                    if (filteredAttendanceRecords.Count == 0)
                    {
                        MessageBox.Show($"No attendance records found for {selectedDate:dd/MM/yyyy}.", 
                                      "No Records", MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }
                    
                    AttendanceDataGrid.ItemsSource = filteredAttendanceRecords;
                    
                    MessageBox.Show($"Showing {filteredAttendanceRecords.Count} attendance records for {selectedDate:dd/MM/yyyy}", 
                                  "Attendance Loaded", MessageBoxButton.OK, MessageBoxImage.Information);
                    dateWindow.Close();
                }
                else
                {
                    MessageBox.Show("Please select a date.", "No Date Selected", 
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            };

            showLatestButton.Click += (s, args) =>
            {
                ShowLatestAttendance();
                MessageBox.Show("Showing attendance for the latest date only.", "Latest Attendance", 
                              MessageBoxButton.OK, MessageBoxImage.Information);
                dateWindow.Close();
            };

            buttonPanel.Children.Add(viewButton);
            buttonPanel.Children.Add(showLatestButton);
            stackPanel.Children.Add(buttonPanel);

            dateWindow.Content = stackPanel;
            dateWindow.ShowDialog();
        }

        private void ClearForm()
        {
            StudentComboBox.SelectedIndex = 0;
            AttendanceDatePicker.SelectedDate = DateTime.Now;
            StatusComboBox.SelectedIndex = 0;
            AttendanceDataGrid.SelectedItem = null;
        }

        private void StudentComboBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Avoid triggering during programmatic changes
            if (!StudentComboBox.IsKeyboardFocusWithin)
                return;

            var searchText = StudentComboBox.Text.ToLower();
            
            if (string.IsNullOrWhiteSpace(searchText))
            {
                // Show all students if search is empty
                filteredStudentNames.Clear();
                foreach (var name in allStudentNames)
                {
                    filteredStudentNames.Add(name);
                }
            }
            else
            {
                // Filter students based on search text
                var filtered = allStudentNames.Where(name => 
                    name.ToLower().Contains(searchText)
                ).ToList();

                filteredStudentNames.Clear();
                foreach (var name in filtered)
                {
                    filteredStudentNames.Add(name);
                }
            }

            // Open dropdown if we have results and user is typing
            if (filteredStudentNames.Count > 0 && !StudentComboBox.IsDropDownOpen)
            {
                StudentComboBox.IsDropDownOpen = true;
            }
        }
    }
}
