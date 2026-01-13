using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using HostelManagementSystem.Services;

namespace HostelManagementSystem
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            // Set default selection
            RoleComboBox.SelectedIndex = 0;
            
            // Apply startup animation
            AnimateLoginForm();
        }
        
        private void AnimateLoginForm()
        {
            // Create fade-in animation
            DoubleAnimation fadeInAnimation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromSeconds(0.5)
            };
            
            // Apply animation to the window
            this.BeginAnimation(UIElement.OpacityProperty, fadeInAnimation);
            
            // Add a subtle bounce animation to the login button to draw attention
            DoubleAnimation buttonAnimation = new DoubleAnimation
            {
                From = 0.95,
                To = 1.05,
                Duration = TimeSpan.FromSeconds(0.6),
                AutoReverse = true,
                RepeatBehavior = new RepeatBehavior(2)
            };
            
            // Apply scale transform to button
            LoginButton.RenderTransform = new System.Windows.Media.ScaleTransform(1, 1);
            LoginButton.RenderTransformOrigin = new Point(0.5, 0.5);
            
            // Animate button after window appears
            var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(0.8) };
            timer.Tick += (s, args) => 
            {
                timer.Stop();
                LoginButton.RenderTransform.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleXProperty, buttonAnimation);
                LoginButton.RenderTransform.BeginAnimation(System.Windows.Media.ScaleTransform.ScaleYProperty, buttonAnimation);
            };
            timer.Start();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            // Simple validation
            if (RoleComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a role.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(UsernameTextBox.Text))
            {
                MessageBox.Show("Please enter a username.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                MessageBox.Show("Please enter a password.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectedRole = ((ComboBoxItem)RoleComboBox.SelectedItem).Content.ToString();
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordBox.Password;
            
            // Add loading effect
            LoginButton.IsEnabled = false;
            LoginButton.Content = "LOGGING IN...";
            
            // Validate credentials against database
            try
            {
                var (isValid, userId, message) = DatabaseConnection.ValidateLogin(username, password);
                
                if (isValid)
                {
                    // Login successful
                    MessageBox.Show($"Welcome {username}!", "Login Successful", 
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    // Open Dashboard
                    var dashboard = new DashboardWindow(selectedRole!, username);
                    dashboard.Show();
                    this.Close();
                }
                else
                {
                    // Login failed
                    MessageBox.Show(message, "Login Failed", 
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                    
                    // Reset form
                    LoginButton.IsEnabled = true;
                    LoginButton.Content = "LOGIN";
                    PasswordBox.Clear();
                    PasswordBox.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred during login:\n{ex.Message}", 
                              "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                
                // Reset form
                LoginButton.IsEnabled = true;
                LoginButton.Content = "LOGIN";
            }
        }

        private void ForgotPasswordButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Password recovery feature will be implemented in future versions.", 
                          "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            // Add fade-out animation before closing
            DoubleAnimation fadeOutAnimation = new DoubleAnimation
            {
                From = 1,
                To = 0,
                Duration = TimeSpan.FromSeconds(0.3)
            };
            
            fadeOutAnimation.Completed += (s, args) => this.Close();
            this.BeginAnimation(UIElement.OpacityProperty, fadeOutAnimation);
        }
    }
}