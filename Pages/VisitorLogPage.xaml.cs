using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using HostelManagementSystem.Models;
using HostelManagementSystem.Services;

namespace HostelManagementSystem.Pages
{
    public partial class VisitorLogPage : Page
    {
        private ObservableCollection<Visitor> visitors = new();
        private ObservableCollection<Student> students = new();

        public VisitorLogPage()
        {
            InitializeComponent();
            LoadStudents();
            LoadVisitors();
            
            // Add event handlers for auto-formatting time input
            CheckInTimeTextBox.TextChanged += TimeTextBox_TextChanged;
            CheckOutTimeTextBox.TextChanged += TimeTextBox_TextChanged;
        }
        
        private void TimeTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                // Prevent recursive calls
                if (textBox.Tag as string == "Updating")
                    return;

                textBox.Tag = "Updating";
                
                int cursorPosition = textBox.SelectionStart;
                string text = textBox.Text.Replace(":", ""); // Remove existing colons
                
                // Only keep digits
                text = new string(text.Where(char.IsDigit).ToArray());
                
                if (text.Length > 4)
                    text = text.Substring(0, 4);
                
                // Auto-format: add colon after 2 digits
                if (text.Length >= 2)
                {
                    text = text.Insert(2, ":");
                    
                    // Adjust cursor position if needed
                    if (cursorPosition == 2)
                        cursorPosition = 3;
                }
                
                textBox.Text = text;
                
                // Restore cursor position
                textBox.SelectionStart = Math.Min(cursorPosition, textBox.Text.Length);
                
                textBox.Tag = null;
            }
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

        private void LoadVisitors()
        {
            visitors = new ObservableCollection<Visitor>(DatabaseConnection.GetAllVisitors());
            VisitorsDataGrid.ItemsSource = visitors;
            
            VisitDatePicker.SelectedDate = DateTime.Now;
            RelationComboBox.SelectedIndex = 0;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateForm())
            {
                var selectedStudent = (Student)StudentComboBox.SelectedItem;
                DateTime? checkInTime = null;
                DateTime? checkOutTime = null;

                // Parse check-in time
                if (TimeSpan.TryParse(CheckInTimeTextBox.Text, out TimeSpan checkInTimeSpan))
                {
                    checkInTime = (VisitDatePicker.SelectedDate ?? DateTime.Now.Date).Add(checkInTimeSpan);
                }

                // Parse check-out time if provided
                if (!string.IsNullOrWhiteSpace(CheckOutTimeTextBox.Text))
                {
                    if (TimeSpan.TryParse(CheckOutTimeTextBox.Text, out TimeSpan checkOutTimeSpan))
                    {
                        checkOutTime = (VisitDatePicker.SelectedDate ?? DateTime.Now.Date).Add(checkOutTimeSpan);
                    }
                }

                var visitor = new Visitor
                {
                    StudentId = selectedStudent.Id,
                    StudentName = selectedStudent.Name,
                    VisitorName = VisitorNameTextBox.Text,
                    Relation = ((ComboBoxItem)RelationComboBox.SelectedItem)?.Content.ToString() ?? "",
                    VisitDate = VisitDatePicker.SelectedDate ?? DateTime.Now,
                    Contact = ContactTextBox.Text,
                    CheckInTime = checkInTime,
                    CheckOutTime = checkOutTime
                };

                var (success, message) = DatabaseConnection.AddVisitor(visitor);
                MessageBox.Show(message, success ? "Success" : "Error", 
                    MessageBoxButton.OK, success ? MessageBoxImage.Information : MessageBoxImage.Error);
                
                if (success)
                {
                    LoadVisitors();
                    ClearForm();
                }
            }
        }

        private void CheckOutButton_Click(object sender, RoutedEventArgs e)
        {
            if (VisitorsDataGrid.SelectedItem is Visitor selectedVisitor)
            {
                if (!selectedVisitor.CheckInTime.HasValue)
                {
                    MessageBox.Show($"Visitor {selectedVisitor.VisitorName} must be checked in first.", 
                                   "Not Checked In", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (selectedVisitor.CheckOutTime.HasValue)
                {
                    MessageBox.Show($"Visitor {selectedVisitor.VisitorName} is already checked out at {selectedVisitor.CheckOutTime:HH:mm}.", 
                                   "Already Checked Out", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var (success, message) = DatabaseConnection.CheckOutVisitor(selectedVisitor.Id);
                MessageBox.Show(message, success ? "Success" : "Error", 
                    MessageBoxButton.OK, success ? MessageBoxImage.Information : MessageBoxImage.Error);
                
                if (success)
                {
                    LoadVisitors();
                }
            }
            else
            {
                MessageBox.Show("Please select a visitor to check out.", "Selection Required", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (VisitorsDataGrid.SelectedItem is Visitor selectedVisitor && ValidateForm())
            {
                var selectedStudent = (Student)StudentComboBox.SelectedItem;
                DateTime? checkInTime = null;
                DateTime? checkOutTime = null;

                // Parse check-in time
                if (TimeSpan.TryParse(CheckInTimeTextBox.Text, out TimeSpan checkInTimeSpan))
                {
                    checkInTime = (VisitDatePicker.SelectedDate ?? DateTime.Now.Date).Add(checkInTimeSpan);
                }

                // Parse check-out time if provided
                if (!string.IsNullOrWhiteSpace(CheckOutTimeTextBox.Text))
                {
                    if (TimeSpan.TryParse(CheckOutTimeTextBox.Text, out TimeSpan checkOutTimeSpan))
                    {
                        checkOutTime = (VisitDatePicker.SelectedDate ?? DateTime.Now.Date).Add(checkOutTimeSpan);
                    }
                }

                selectedVisitor.StudentId = selectedStudent.Id;
                selectedVisitor.StudentName = selectedStudent.Name;
                selectedVisitor.VisitorName = VisitorNameTextBox.Text;
                selectedVisitor.Relation = ((ComboBoxItem)RelationComboBox.SelectedItem)?.Content.ToString() ?? "";
                selectedVisitor.VisitDate = VisitDatePicker.SelectedDate ?? DateTime.Now;
                selectedVisitor.Contact = ContactTextBox.Text;
                selectedVisitor.CheckInTime = checkInTime;
                selectedVisitor.CheckOutTime = checkOutTime;

                var (success, message) = DatabaseConnection.UpdateVisitor(selectedVisitor);
                MessageBox.Show(message, success ? "Success" : "Error", 
                    MessageBoxButton.OK, success ? MessageBoxImage.Information : MessageBoxImage.Error);
                
                if (success)
                {
                    LoadVisitors();
                    ClearForm();
                }
            }
            else
            {
                MessageBox.Show("Please select a visitor entry to edit.", "Selection Required", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (VisitorsDataGrid.SelectedItem is Visitor selectedVisitor)
            {
                var result = MessageBox.Show($"Are you sure you want to delete the visitor entry for {selectedVisitor.VisitorName}?", 
                                           "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    var (success, message) = DatabaseConnection.DeleteVisitor(selectedVisitor.Id);
                    MessageBox.Show(message, success ? "Success" : "Error", 
                        MessageBoxButton.OK, success ? MessageBoxImage.Information : MessageBoxImage.Error);
                    
                    if (success)
                    {
                        LoadVisitors();
                        ClearForm();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a visitor entry to delete.", "Selection Required", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ViewHistoryButton_Click(object sender, RoutedEventArgs e)
        {
            if (StudentComboBox.SelectedItem != null)
            {
                var selectedStudent = (Student)StudentComboBox.SelectedItem;
                var studentVisitors = visitors.Where(v => v.StudentId == selectedStudent.Id).OrderByDescending(v => v.VisitDate).ToList();

                if (studentVisitors.Any())
                {
                    string message = $"Visitor History for {selectedStudent.Name}:\n\n";
                    foreach (var visitor in studentVisitors)
                    {
                        message += $"• {visitor.VisitorName} ({visitor.Relation}) - {visitor.VisitDate:dd/MM/yyyy} - {visitor.Contact}\n";
                    }

                    MessageBox.Show(message, "Student Visitor History", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show($"No visitor history found for {selectedStudent.Name}.", "No Records", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Please select a student to view history.", "Selection Required", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void TodayVisitorsButton_Click(object sender, RoutedEventArgs e)
        {
            var todayVisitors = visitors.Where(v => v.VisitDate.Date == DateTime.Now.Date).ToList();

            if (todayVisitors.Any())
            {
                string message = $"Today's Visitors ({DateTime.Now:dd/MM/yyyy}):\n\n";
                foreach (var visitor in todayVisitors)
                {
                    message += $"• {visitor.VisitorName} visiting {visitor.StudentName} ({visitor.Relation}) - {visitor.Contact}\n";
                }

                MessageBox.Show(message, "Today's Visitors", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("No visitors recorded for today.", "No Records", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void VisitorsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (VisitorsDataGrid.SelectedItem is Visitor selectedVisitor)
            {
                // Set student combobox by StudentId
                for (int i = 0; i < students.Count; i++)
                {
                    if (students[i].Id == selectedVisitor.StudentId)
                    {
                        StudentComboBox.SelectedIndex = i;
                        break;
                    }
                }

                VisitorNameTextBox.Text = selectedVisitor.VisitorName;

                // Set relation combobox
                for (int i = 0; i < RelationComboBox.Items.Count; i++)
                {
                    if (((ComboBoxItem)RelationComboBox.Items[i]).Content.ToString() == selectedVisitor.Relation)
                    {
                        RelationComboBox.SelectedIndex = i;
                        break;
                    }
                }

                VisitDatePicker.SelectedDate = selectedVisitor.VisitDate;
                ContactTextBox.Text = selectedVisitor.Contact;
                
                // Update time fields
                UpdateTimeFields(selectedVisitor);
            }
        }

        private void UpdateTimeFields(Visitor visitor)
        {
            CheckInTimeTextBox.Text = visitor.CheckInTime?.ToString("HH:mm") ?? "";
            CheckOutTimeTextBox.Text = visitor.CheckOutTime?.ToString("HH:mm") ?? "";
        }

        private bool ValidateForm()
        {
            if (StudentComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a student.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(VisitorNameTextBox.Text))
            {
                MessageBox.Show("Please enter visitor name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (RelationComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select relation.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!VisitDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Please select visit date.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(ContactTextBox.Text))
            {
                MessageBox.Show("Please enter contact number.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(CheckInTimeTextBox.Text))
            {
                MessageBox.Show("Please enter check-in time (HH:mm format).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            // Strict HH:mm format validation (24-hour format)
            var timeRegex = new Regex(@"^([01]?[0-9]|2[0-3]):[0-5][0-9]$");
            if (!timeRegex.IsMatch(CheckInTimeTextBox.Text))
            {
                MessageBox.Show("Check-in time must be in HH:mm format (e.g., 14:30, 09:15).\nValid hours: 00-23, Valid minutes: 00-59", 
                    "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!TimeSpan.TryParse(CheckInTimeTextBox.Text, out _))
            {
                MessageBox.Show("Please enter a valid check-in time in HH:mm format (e.g., 14:30).", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            // Validate check-out time format if provided
            if (!string.IsNullOrWhiteSpace(CheckOutTimeTextBox.Text))
            {
                if (!timeRegex.IsMatch(CheckOutTimeTextBox.Text))
                {
                    MessageBox.Show("Check-out time must be in HH:mm format (e.g., 17:45, 22:30).\nValid hours: 00-23, Valid minutes: 00-59", 
                        "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                if (!TimeSpan.TryParse(CheckOutTimeTextBox.Text, out TimeSpan checkOutTimeSpan))
                {
                    MessageBox.Show("Please enter a valid check-out time in HH:mm format.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                
                // Validate that check-out time is greater than check-in time
                if (TimeSpan.TryParse(CheckInTimeTextBox.Text, out TimeSpan checkInTimeSpan))
                {
                    if (checkOutTimeSpan <= checkInTimeSpan)
                    {
                        MessageBox.Show("Check-out time must be greater than check-in time.\n\nCheck-in: " + CheckInTimeTextBox.Text + "\nCheck-out: " + CheckOutTimeTextBox.Text, 
                            "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return false;
                    }
                }
            }

            return true;
        }

        private void ClearForm()
        {
            if (students.Count > 0)
                StudentComboBox.SelectedIndex = 0;
            VisitorNameTextBox.Text = "";
            RelationComboBox.SelectedIndex = 0;
            VisitDatePicker.SelectedDate = DateTime.Now;
            CheckInTimeTextBox.Text = "";
            CheckOutTimeTextBox.Text = "";
            ContactTextBox.Text = "";
            VisitorsDataGrid.SelectedItem = null;
        }
    }
}
