using System.Linq;
using E3_Barroc_Intens.Data;
using E3_Barroc_Intens.Helpers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;

namespace E3_Barroc_Intens.Views
{
    public sealed partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            TryLogin();
        }

       
        private void PasswordInput_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == VirtualKey.Enter)
            {
                TryLogin();
            }
        }
  
        private void UsernameInput_TextChanged(object sender, TextChangedEventArgs e)
        {
            ErrorInfoBar.IsOpen = false;
        }

        private void PasswordInput_PasswordChanged(object sender, RoutedEventArgs e)
        {
            ErrorInfoBar.IsOpen = false;
        }

        private void TryLogin()
        {
            if (string.IsNullOrWhiteSpace(UsernameInput.Text) || string.IsNullOrEmpty(PasswordInput.Password))
            {
                ErrorInfoBar.IsOpen = true;
                return;
            }

            using var db = new AppDbContext();

            string username = UsernameInput.Text.Trim();
            var user = db.Users.FirstOrDefault(u => u.Username == username);

            if (user == null
                || !user.IsActive
                || !PasswordHelper.Verify(PasswordInput.Password, user.PasswordHash))
            {
                ErrorInfoBar.IsOpen = true;
                return;
            }

            Session.Login(user);

            var mainWindow = new MainWindow();
            mainWindow.Activate();
            Close();
        }
    }
}