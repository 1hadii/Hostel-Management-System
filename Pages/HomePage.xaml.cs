using System.Windows;
using System.Windows.Controls;
using HostelManagementSystem.Services;

namespace HostelManagementSystem.Pages
{
    public partial class HomePage : Page
    {
        public HomePage()
        {
            InitializeComponent();
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                var stats = DatabaseConnection.GetDashboardStatistics();

                TotalStudentsTextBlock.Text = stats.totalStudents.ToString();
                TotalRoomsTextBlock.Text = stats.totalRooms.ToString();
                TotalStaffTextBlock.Text = stats.totalStaff.ToString();
                PendingComplaintsTextBlock.Text = stats.pendingComplaints.ToString();
                AvailableRoomsTextBlock.Text = stats.availableRooms.ToString();
                FeesDueTextBlock.Text = $"${stats.feesDue:N0}";
                VisitorsTodayTextBlock.Text = stats.visitorsToday.ToString();
                AttendanceRateTextBlock.Text = $"{stats.attendanceRate:F1}%";
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error loading dashboard data: {ex.Message}", 
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddStudentButton_Click(object sender, RoutedEventArgs e)
        {
            var parentWindow = Window.GetWindow(this);
            if (parentWindow is DashboardWindow dashboard)
            {
                dashboard.NavigateToStudents();
            }
        }

        private void AssignRoomButton_Click(object sender, RoutedEventArgs e)
        {
            var parentWindow = Window.GetWindow(this);
            if (parentWindow is DashboardWindow dashboard)
            {
                dashboard.NavigateToRooms();
            }
        }

        private void RecordPaymentButton_Click(object sender, RoutedEventArgs e)
        {
            var parentWindow = Window.GetWindow(this);
            if (parentWindow is DashboardWindow dashboard)
            {
                dashboard.NavigateToFees();
            }
        }

        private void MarkAttendanceButton_Click(object sender, RoutedEventArgs e)
        {
            var parentWindow = Window.GetWindow(this);
            if (parentWindow is DashboardWindow dashboard)
            {
                dashboard.NavigateToAttendance();
            }
        }

        private void AddVisitorButton_Click(object sender, RoutedEventArgs e)
        {
            var parentWindow = Window.GetWindow(this);
            if (parentWindow is DashboardWindow dashboard)
            {
                dashboard.NavigateToVisitors();
            }
        }

        private void ViewReportsButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Reports feature will be implemented in the next version.", 
                           "Coming Soon", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
