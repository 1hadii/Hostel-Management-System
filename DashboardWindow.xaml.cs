using System;
using System.Windows;
using System.Windows.Controls;
using HostelManagementSystem.Pages;
using HostelManagementSystem.Services;

namespace HostelManagementSystem
{
    public partial class DashboardWindow : Window
    {
        public DashboardWindow(string role, string username)
        {
            InitializeComponent();
            
            UserInfoTextBlock.Text = $"{role} - {username}";
            WelcomeMessage.Text = $"Logged in as {role}: {username}";
            
            // Load hero banner statistics
            LoadHeroBannerData();
            
            // Load home page by default
            LoadHomePage();
        }

        private void LoadHeroBannerData()
        {
            try
            {
                var stats = DatabaseConnection.GetDashboardStatistics();

                HeroTotalStudentsTextBlock.Text = stats.totalStudents.ToString();
                HeroAvailableRoomsTextBlock.Text = stats.availableRooms.ToString();
                HeroVisitorsTodayTextBlock.Text = stats.visitorsToday.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading hero banner data: {ex.Message}", 
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void NavigationButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                var buttonName = button?.Name;

                // Hide hero banner for non-home pages
                HeroBanner.Visibility = Visibility.Collapsed;

                switch (buttonName)
                {
                    case "StudentsButton":
                        MainContentFrame.Navigate(new StudentManagementPage());
                        break;
                    case "RoomsButton":
                        MainContentFrame.Navigate(new RoomManagementPage());
                        break;
                    case "HostelsButton":
                        MainContentFrame.Navigate(new HostelManagementPage());
                        break;
                    case "StaffButton":
                        MainContentFrame.Navigate(new StaffManagementPage());
                        break;
                    case "FeesButton":
                        MainContentFrame.Navigate(new FeeManagementPage());
                        break;
                    case "VisitorsButton":
                        MainContentFrame.Navigate(new VisitorLogPage());
                        break;
                    case "ComplaintsButton":
                        MainContentFrame.Navigate(new ComplaintsPage());
                        break;
                    case "AttendanceButton":
                        MainContentFrame.Navigate(new AttendancePage());
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error navigating to page: {ex.Message}\n\nDetails: {ex.ToString()}", 
                               "Navigation Error", 
                               MessageBoxButton.OK, 
                               MessageBoxImage.Error);
            }
        }
        
        private void HomeIconButton_Click(object sender, RoutedEventArgs e)
        {
            LoadHomePage();
        }
        
        public void LoadHomePage()
        {
            try
            {
                HeroBanner.Visibility = Visibility.Visible;
                MainContentFrame.Navigate(new HomePage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error navigating to Home page: {ex.Message}\n\nDetails: {ex.ToString()}", 
                               "Navigation Error", 
                               MessageBoxButton.OK, 
                               MessageBoxImage.Error);
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?", 
                                       "Confirm Logout", 
                                       MessageBoxButton.YesNo, 
                                       MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                var loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }
        
        // Public methods to navigate to different pages - can be called from HomePage
        public void NavigateToStudents()
        {
            NavigateToPage(new StudentManagementPage());
        }
        
        public void NavigateToRooms()
        {
            NavigateToPage(new RoomManagementPage());
        }
        
        public void NavigateToFees()
        {
            NavigateToPage(new FeeManagementPage());
        }
        
        public void NavigateToAttendance()
        {
            NavigateToPage(new AttendancePage());
        }
        
        public void NavigateToVisitors()
        {
            NavigateToPage(new VisitorLogPage());
        }
        
        public void NavigateToComplaints()
        {
            NavigateToPage(new ComplaintsPage());
        }
        
        private void NavigateToPage(Page page)
        {
            try
            {
                HeroBanner.Visibility = Visibility.Collapsed;
                MainContentFrame.Navigate(page);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error navigating to page: {ex.Message}\n\nDetails: {ex.ToString()}", 
                               "Navigation Error", 
                               MessageBoxButton.OK, 
                               MessageBoxImage.Error);
            }
        }
    }
}
