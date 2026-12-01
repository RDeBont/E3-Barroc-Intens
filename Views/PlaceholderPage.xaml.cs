using E3_Barroc_Intens.Helpers;
using E3_Barroc_Intens.Models.Enums;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace E3_Barroc_Intens.Views
{
    public sealed partial class PlaceholderPage : Page
    {
        public PlaceholderPage()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            TitleText.Text = e.Parameter as string ?? string.Empty;
            Loaded += PlaceholderPage_Loaded;

            // Voorbeeld van een permissiecheck: EditPanel alleen tonen als de gebruiker de rol heeft
            bool canEdit = Permissions.HasRole(Role.Sales);

            if (!canEdit)
            {
                EditPanel.Visibility = Visibility.Collapsed;
            }
        }

        // SG - Pas na het laden kijken: MainWindow wist de geschiedenis direct na een menuklik
        private void PlaceholderPage_Loaded(object sender, RoutedEventArgs e)
        {
            Loaded -= PlaceholderPage_Loaded;
            TerugKnop.Visibility = Frame.CanGoBack ? Visibility.Visible : Visibility.Collapsed;
        }

        private void TerugKnop_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
        }
    }
}