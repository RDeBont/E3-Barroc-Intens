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

            //voorbeeld van hoe je permissies kan checken. In dit geval wordt de EditPanel alleen getoond als de gebruiker een van de opgegeven rollen heeft.
            bool canEdit = Permissions.HasRole(Role.Sales);

            if (!canEdit)
            {
                EditPanel.Visibility = Visibility.Collapsed;
            }
        }
    } 
}
