using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using E3_Barroc_Intens.Data;
using E3_Barroc_Intens.Helpers;
using E3_Barroc_Intens.Models;
using E3_Barroc_Intens.Models.Enums;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace E3_Barroc_Intens.Views
{
    public sealed partial class AdminPage : Page
    {
        // 0 = nieuw account
        private int _userId;
        private bool _canEdit;

        public AdminPage()
        {
            InitializeComponent();
        }

        // Lijst ophalen bij openen van de pagina
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            // Alleen admin mag aanmaken en wijzigen
            _canEdit = Permissions.HasRole(Role.Admin);

            if (_canEdit)
            {
                newAccountButton.Visibility = Visibility.Visible;
            }
            else
            {
                newAccountButton.Visibility = Visibility.Collapsed;
            }

            LoadAccounts();
        }

        private void LoadAccounts()
        {
            using var db = new AppDbContext();

            // Zoeken op naam of gebruikersnaam
            string search = searchTextBox.Text.Trim();
            var users = db.Users.Where(u => u.Name.Contains(search) || u.Username.Contains(search));

            // Filter op rol, Tag is de naam uit de enum
            if (roleFilterComboBox.SelectedItem is ComboBoxItem selectedItem && (string)selectedItem.Tag != "All")
            {
                var role = Enum.Parse<Role>((string)selectedItem.Tag);
                users = users.Where(u => u.Role == role);
            }

            var list = users.OrderBy(u => u.Name).ToList();
            accountsListView.ItemsSource = list;

            noAccountsTextBlock.Visibility = list.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void searchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadAccounts();
        }

        private void roleFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (accountsListView == null)
            {
                return;
            }

            LoadAccounts();
        }

        private void newAccountButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_canEdit)
            {
                return;
            }

            _userId = 0;
            accountDialogTitleTextBlock.Text = "Nieuw account";
            passwordLabelTextBlock.Text = "Wachtwoord";

            nameTextBox.Text = "";
            usernameTextBox.Text = "";
            roleComboBox.SelectedIndex = -1;
            passwordBox.Password = "";
            activeCheckBox.IsChecked = true;

            ShowAccountDialog();
        }

        private void accountsListView_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (!_canEdit)
            {
                return;
            }

            var user = (User)e.ClickedItem;

            _userId = user.Id;
            accountDialogTitleTextBlock.Text = "Account bewerken";
            passwordLabelTextBlock.Text = "Nieuw wachtwoord";

            nameTextBox.Text = user.Name;
            usernameTextBox.Text = user.Username;
            SelectRole(user.Role);
            passwordBox.Password = "";
            activeCheckBox.IsChecked = user.IsActive;

            ShowAccountDialog();

            // Admin account mag niet gewijzigd worden
            if (user.Role == Role.Admin)
            {
                accountContentDialog.IsPrimaryButtonEnabled = false;
                ShowError("Het Admin account kan niet gewijzigd worden.");
            }
        }

        // Opslaan gebeurt in PrimaryButtonClick
        private void ShowAccountDialog()
        {
            dialogMessageTextBlock.Visibility = Visibility.Collapsed;
            accountContentDialog.IsPrimaryButtonEnabled = true;
            _ = accountContentDialog.ShowAsync();
        }

        // Opslaan, bij een fout blijft de dialoog open
        private void accountContentDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            if (!_canEdit)
            {
                return;
            }

            using var db = new AppDbContext();
            User? user;

            if (_userId == 0)
            {
                user = new User();
            }
            else
            {
                user = db.Users.FirstOrDefault(u => u.Id == _userId);
                if (user == null)
                {
                    ShowError("Dit account bestaat niet (meer).");
                    args.Cancel = true;
                    return;
                }

                // Check of het geen admin account is
                if (user.Role == Role.Admin)
                {
                    ShowError("Het Admin account kan niet gewijzigd worden.");
                    args.Cancel = true;
                    return;
                }
            }

            user.Name = nameTextBox.Text.Trim();
            user.Username = usernameTextBox.Text.Trim();
            user.IsActive = activeCheckBox.IsChecked == true;

            // Leeg laten = oude wachtwoord blijft
            if (passwordBox.Password != "")
            {
                user.PasswordHash = PasswordHelper.Hash(passwordBox.Password);
            }

            var errors = new List<string>();

            if (roleComboBox.SelectedItem is ComboBoxItem selectedRole)
            {
                user.Role = Enum.Parse<Role>((string)selectedRole.Tag);
            }
            else
            {
                errors.Add("Kies een rol.");
            }

            // Validatie via de attributen in User
            var context = new ValidationContext(user, null, null);
            var results = new List<ValidationResult>();
            if (!Validator.TryValidateObject(user, context, results, true))
            {
                errors.AddRange(results.Select(r => r.ErrorMessage ?? ""));
            }

            // Gebruikersnaam moet uniek zijn
            if (db.Users.Any(u => u.Username == user.Username && u.Id != _userId))
            {
                errors.Add("Deze gebruikersnaam bestaat al.");
            }

            if (errors.Count > 0)
            {
                ShowError(string.Join("\n", errors));
                args.Cancel = true;
                return;
            }

            if (_userId == 0)
            {
                db.Users.Add(user);
            }

            db.SaveChanges();
            LoadAccounts();
        }

        // Zet de combobox op de rol van de user
        private void SelectRole(Role role)
        {
            roleComboBox.SelectedItem = roleComboBox.Items
                .Cast<ComboBoxItem>()
                .FirstOrDefault(item => (string)item.Tag == role.ToString());
        }

        private void ShowError(string message)
        {
            dialogMessageTextBlock.Text = message;
            dialogMessageTextBlock.Visibility = Visibility.Visible;
        }
    }
}
