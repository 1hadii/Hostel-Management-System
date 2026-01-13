using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using HostelManagementSystem.Models;
using HostelManagementSystem.Services;

namespace HostelManagementSystem.Pages
{
    public class BoolToStatusConverter : IValueConverter
    {
        public static readonly BoolToStatusConverter Instance = new BoolToStatusConverter();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isPaid)
            {
                return isPaid ? "Paid" : "Pending";
            }
            return "Unknown";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value?.ToString() == "Paid";
        }
    }

    public partial class FeeManagementPage : Page
    {
        private ObservableCollection<Fee> fees = new();
        private ObservableCollection<Student> students = new();

        public FeeManagementPage()
        {
            InitializeComponent();
            LoadStudents();
            LoadFees();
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

        private void LoadFees()
        {
            fees = new ObservableCollection<Fee>(DatabaseConnection.GetAllFees());
            FeesDataGrid.ItemsSource = fees;
            
            DueDatePicker.SelectedDate = DateTime.Now.AddDays(30);
            StatusComboBox.SelectedIndex = 0;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (ValidateForm())
            {
                var selectedStudent = (Student)StudentComboBox.SelectedItem;
                var fee = new Fee
                {
                    StudentId = selectedStudent.Id,
                    StudentName = selectedStudent.Name,
                    Amount = decimal.Parse(AmountTextBox.Text),
                    DueDate = DueDatePicker.SelectedDate ?? DateTime.Now,
                    IsPaid = ((ComboBoxItem)StatusComboBox.SelectedItem)?.Content.ToString() == "Paid"
                };

                var (success, message) = DatabaseConnection.AddFee(fee);
                MessageBox.Show(message, success ? "Success" : "Error", 
                    MessageBoxButton.OK, success ? MessageBoxImage.Information : MessageBoxImage.Error);
                
                if (success)
                {
                    LoadFees();
                    ClearForm();
                }
            }
        }

        private void RecordPaymentButton_Click(object sender, RoutedEventArgs e)
        {
            if (FeesDataGrid.SelectedItem is Fee selectedFee)
            {
                if (!selectedFee.IsPaid)
                {
                    var (success, message) = DatabaseConnection.RecordPayment(selectedFee.Id);
                    MessageBox.Show(message, success ? "Success" : "Error", 
                        MessageBoxButton.OK, success ? MessageBoxImage.Information : MessageBoxImage.Error);
                    
                    if (success)
                    {
                        LoadFees();
                    }
                }
                else
                {
                    MessageBox.Show("This fee has already been paid.", "Already Paid", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Please select a fee record to record payment.", "Selection Required", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (fees == null || FeesDataGrid == null)
                return;
                
            if (SortComboBox?.SelectedItem is ComboBoxItem selectedItem)
            {
                var sortOption = selectedItem.Content.ToString();
                
                switch (sortOption)
                {
                    case "All Records":
                        FeesDataGrid.ItemsSource = fees;
                        break;
                    
                    case "Pending Fees Only":
                        FeesDataGrid.ItemsSource = new ObservableCollection<Fee>(fees.Where(f => !f.IsPaid));
                        break;
                    
                    case "Paid Fees Only":
                        FeesDataGrid.ItemsSource = new ObservableCollection<Fee>(fees.Where(f => f.IsPaid));
                        break;
                    
                    case "Overdue Fees Only":
                        FeesDataGrid.ItemsSource = new ObservableCollection<Fee>(fees.Where(f => !f.IsPaid && f.DueDate < DateTime.Now));
                        break;
                }
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (FeesDataGrid.SelectedItem is Fee selectedFee && ValidateForm())
            {
                var selectedStudent = (Student)StudentComboBox.SelectedItem;
                selectedFee.StudentId = selectedStudent.Id;
                selectedFee.StudentName = selectedStudent.Name;
                selectedFee.Amount = decimal.Parse(AmountTextBox.Text);
                selectedFee.DueDate = DueDatePicker.SelectedDate ?? DateTime.Now;
                selectedFee.IsPaid = ((ComboBoxItem)StatusComboBox.SelectedItem)?.Content.ToString() == "Paid";

                var (success, message) = DatabaseConnection.UpdateFee(selectedFee);
                MessageBox.Show(message, success ? "Success" : "Error", 
                    MessageBoxButton.OK, success ? MessageBoxImage.Information : MessageBoxImage.Error);
                
                if (success)
                {
                    LoadFees();
                    ClearForm();
                }
            }
            else
            {
                MessageBox.Show("Please select a fee record to edit.", "Selection Required", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (FeesDataGrid.SelectedItem is Fee selectedFee)
            {
                var result = MessageBox.Show($"Are you sure you want to delete the fee record for {selectedFee.StudentName}?", 
                                           "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
                
                if (result == MessageBoxResult.Yes)
                {
                    var (success, message) = DatabaseConnection.DeleteFee(selectedFee.Id);
                    MessageBox.Show(message, success ? "Success" : "Error", 
                        MessageBoxButton.OK, success ? MessageBoxImage.Information : MessageBoxImage.Error);
                    
                    if (success)
                    {
                        LoadFees();
                        ClearForm();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a fee record to delete.", "Selection Required", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void FeesDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FeesDataGrid.SelectedItem is Fee selectedFee)
            {
                // Set student combobox by StudentId
                for (int i = 0; i < students.Count; i++)
                {
                    if (students[i].Id == selectedFee.StudentId)
                    {
                        StudentComboBox.SelectedIndex = i;
                        break;
                    }
                }

                AmountTextBox.Text = selectedFee.Amount.ToString();
                DueDatePicker.SelectedDate = selectedFee.DueDate;

                // Set status combobox
                StatusComboBox.SelectedIndex = selectedFee.IsPaid ? 1 : 0;
            }
        }

        private bool ValidateForm()
        {
            if (StudentComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a student.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(AmountTextBox.Text) || !decimal.TryParse(AmountTextBox.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid amount.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!DueDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Please select a due date.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (StatusComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select payment status.", "Validation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            if (students.Count > 0)
                StudentComboBox.SelectedIndex = 0;
            AmountTextBox.Text = "";
            DueDatePicker.SelectedDate = DateTime.Now.AddDays(30);
            StatusComboBox.SelectedIndex = 0;
            FeesDataGrid.SelectedItem = null;
        }
    }
}
