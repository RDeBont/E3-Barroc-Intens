using System.Collections.Generic;
using E3_Barroc_Intens.Helpers;
using E3_Barroc_Intens.Models;
using E3_Barroc_Intens.Models.Enums;
using E3_Barroc_Intens.Views;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace E3_Barroc_Intens
{
    public sealed partial class MainWindow : Window
    {
        private readonly List<Button> _menuButtons = new();

        public MainWindow()
        {
            InitializeComponent();
            ShowCurrentUser();

            User? user = Session.CurrentUser;
            if (user != null)
            {
                SetMenu(user.IsHead ? GetHeadMenu() : GetMenuForRole(user.Role));
            }
        }

        private static List<NavItem> GetHeadMenu()
        {
            return new List<NavItem>
            {   // Worden later vervangen door de juiste pagina's, maar voorlopig is dit een placeholder
                new("Overzicht", typeof(PlaceholderPage)),
                new("Klanten en Prospects", typeof(CustomersPage)),
                new("Sales", typeof(PlaceholderPage)),
                new("Finance", typeof(PlaceholderPage)),
                new("Inkoop", typeof(PlaceholderPage)),
                new("Maintenance", typeof(PlaceholderPage))
            };
        }

        private static List<NavItem> GetMenuForRole(Role role)
        {
            switch (role)
            {
                case Role.Admin:
                    return new List<NavItem>
                    {
                        new("Accounts", typeof(PlaceholderPage))
                    };

                case Role.Sales:
                    return new List<NavItem>
                    {
                        new("Klanten & prospects", typeof(CustomersPage)),
                        new("Offertes", typeof(PlaceholderPage)),
                        new("Contracten", typeof(PlaceholderPage))
                    };

                case Role.Finance:
                    return new List<NavItem>
                    {
                        new("Facturen", typeof(PlaceholderPage)),
                        new("Contracten", typeof(PlaceholderPage)),
                        new("Klanten (BKR)", typeof(CustomersPage)),
                        new("Inkomsten & uitgaven", typeof(PlaceholderPage))
                    };

                case Role.Purchasing:
                    return new List<NavItem>
                    {
                        new("Producten & voorraad", typeof(PlaceholderPage)),
                        new("Bijbestellingen", typeof(PlaceholderPage)),
                        new("Onderdelenmeldingen", typeof(PlaceholderPage)),
                        new("Leveranciers", typeof(PlaceholderPage)),
                        new("Opdrachtbonnen", typeof(PlaceholderPage))
                    };

                case Role.Planner:
                    return new List<NavItem>
                    {
                        new("Planning", typeof(PlaceholderPage)),
                        new("Storingen", typeof(PlaceholderPage)),
                        new("Machines", typeof(PlaceholderPage))
                    };

                case Role.Technician:
                    return new List<NavItem>
                    {
                        new("Mijn afspraken", typeof(PlaceholderPage)),
                        new("Storingen", typeof(PlaceholderPage)),
                        new("Machines", typeof(PlaceholderPage))
                    };

                default:
                    return new List<NavItem>();
            }
        }

        public void SetMenu(IEnumerable<NavItem> items)
        {
            MenuPanel.Children.Clear();
            _menuButtons.Clear();

            foreach (NavItem item in items)
            {
                var button = new Button
                {
                    Content = item.Title,
                    Tag = item,
                    Style = (Style)Application.Current.Resources["MenuKnopStyle"]
                };
                button.Click += MenuButton_Click;

                MenuPanel.Children.Add(button);
                _menuButtons.Add(button);
            }

            if (_menuButtons.Count > 0)
            {
                OpenPage(_menuButtons[0]);
            }
        }

        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            OpenPage((Button)sender);
        }

        private void OpenPage(Button selected)
        {
            var item = (NavItem)selected.Tag;
            detailFrame.Navigate(item.PageType, item.Title);

            // SG - Een menuknop is altijd het beginpunt: daarachter hoort geen "terug"-geschiedenis
            detailFrame.BackStack.Clear();

            foreach (Button button in _menuButtons)
            {
                string styleKey = button == selected ? "MenuKnopActiefStyle" : "MenuKnopStyle";
                button.Style = (Style)Application.Current.Resources[styleKey];
            }
        }

        private void ShowCurrentUser()
        {
            User? user = Session.CurrentUser;
            if (user == null)
            {
                UserInfoText.Text = string.Empty;
                return;
            }

            string role = user.IsHead ? $"Hoofd {user.Role}" : user.Role.ToString();
            UserInfoText.Text = $"{user.Name} · {role}";
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            Session.Logout();

            var loginWindow = new LoginWindow();
            loginWindow.Activate();
            Close();
        }
    }
}