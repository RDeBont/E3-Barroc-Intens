using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace E3_Barroc_Intens.Views
{
    // Offerteoverzicht (scherm 08).
    // Vanuit het menu: alle offertes. Vanuit het klantscherm: alleen de offertes van die klant.
    // De logica (laden, zoeken, filteren, rechten) volgt in het C#-ticket.
    public sealed partial class QuotesPage : Page
    {
        // Id van de klant waarvan we de offertes tonen. null = alle offertes (vanuit het menu).
        private int? _customerId;

        public QuotesPage()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            // Het klantscherm stuurt het klant-Id mee: Frame.Navigate(typeof(QuotesPage), customerId)
            // Het menu stuurt de titel (een string) mee: dan tonen we alle offertes.
            _customerId = e.Parameter is int id ? id : null;

            // TODO C#-ticket:
            // - backButton alleen tonen als _customerId != null
            // - newQuoteButton alleen tonen voor Sales en Admin (Permissions.HasRole)
            // - titleTextBlock: "Offertes" of "Offertes van <klant>"
            // - offertes laden in quotesListView, noQuotesTextBlock tonen als de lijst leeg is
        }

        // Zoeken op klantnaam
        private void searchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // TODO C#-ticket: lijst opnieuw laden met de zoekterm uit searchTextBox
        }

        // Alle statusknoppen gebruiken deze methode. De Tag van de knop is "All" of de naam van een QuoteStatus.
        private void statusFilterButton_Click(object sender, RoutedEventArgs e)
        {
            // TODO C#-ticket:
            // - gekozen status onthouden uit ((Button)sender).Tag
            // - alle knoppen in statusFilterPanel SegmentButtonStyle geven, de gekozen knop SegmentButtonActiveStyle
            // - lijst opnieuw laden
        }

        private void quotesListView_ItemClick(object sender, ItemClickEventArgs e)
        {
            // TODO C#-ticket: Frame.Navigate(typeof(QuoteDetailPage), QuoteDetailRequest.Open(((Contract)e.ClickedItem).Id));
        }

        // Nieuwe offerte; vanuit een klant staat die klant al ingevuld
        private void newQuoteButton_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(QuoteDetailPage), QuoteDetailRequest.New(_customerId));
        }

        private void backButton_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
        }
    }
}
