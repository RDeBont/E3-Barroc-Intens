using System.Linq;
using E3_Barroc_Intens.Data;
using E3_Barroc_Intens.Helpers;
using E3_Barroc_Intens.Models;
using E3_Barroc_Intens.Models.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace E3_Barroc_Intens.Views
{
    // Offerteoverzicht (scherm 08).
    // Vanuit het menu: alle offertes. Vanuit het klantscherm: alleen de offertes van die klant.
    public sealed partial class QuotesPage : Page
    {
        // !! Id van de klant waarvan we de offertes tonen. null = alle offertes (vanuit het menu).
        private int? _customerId;

        // Gekozen statusfilter: "All" of de naam van een QuoteStatus (staat in de Tag van de knop)
        private string _statusFilter = "All";

        public QuotesPage()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            // !! Het klantscherm stuurt het klant-Id mee: Frame.Navigate(typeof(QuotesPage), _customerId)
            // Het menu stuurt de titel (een string) mee: dan tonen we alle offertes.
            _customerId = e.Parameter is int id ? id : null;

            backButton.Visibility = _customerId != null ? Visibility.Visible : Visibility.Collapsed;
            newQuoteButton.Visibility = Permissions.HasRole(Role.Sales, Role.Admin) ? Visibility.Visible : Visibility.Collapsed;

            ShowTitle();
            LoadQuotes();
        }

        // !! "Offertes" of, vanuit een klant, "Offertes van Hotel Zuid"
        private void ShowTitle()
        {
            if (_customerId == null)
            {
                titleTextBlock.Text = "Offertes";
                return;
            }

            using var db = new AppDbContext();
            var customer = db.Customers.FirstOrDefault(c => c.Id == _customerId);

            if (customer != null)
            {
                titleTextBlock.Text = $"Offertes van {customer.Name}";
            }
        }

        private void LoadQuotes()
        {
            using var db = new AppDbContext();

            // !! Met de klant (voor de naam) en de regels + producten (nodig voor de bedragen)
            var quotes = db.Contracts
                .Include(c => c.Customer)
                .Include(c => c.Lines).ThenInclude(l => l.Product)
                .AsQueryable();

            if (_customerId != null)
            {
                quotes = quotes.Where(c => c.CustomerId == _customerId);
            }

            // Zoeken op klantnaam
            if (!string.IsNullOrWhiteSpace(searchTextBox.Text))
            {
                quotes = quotes.Where(c => c.Customer.Name.Contains(searchTextBox.Text));
            }

            // Filteren op status
            if (_statusFilter != "All")
            {
                var status = System.Enum.Parse<QuoteStatus>(_statusFilter);
                quotes = quotes.Where(c => c.Status == status);
            }

            var list = quotes.OrderByDescending(c => c.QuoteDate).ToList();
            quotesListView.ItemsSource = list;

            noQuotesTextBlock.Visibility = list.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void searchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadQuotes();
        }

        // Alle statusknoppen gebruiken deze methode
        private void statusFilterButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedButton = (Button)sender;
            _statusFilter = (string)selectedButton.Tag;

            // De gekozen knop wordt donker, de andere wit
            foreach (Button button in statusFilterPanel.Children.OfType<Button>())
            {
                button.Style = (Style)Resources["SegmentButtonStyle"];
            }
            selectedButton.Style = (Style)Resources["SegmentButtonActiveStyle"];

            LoadQuotes();
        }

        private void quotesListView_ItemClick(object sender, ItemClickEventArgs e)
        {
            var quote = (Contract)e.ClickedItem;
            Frame.Navigate(typeof(QuoteDetailPage), QuoteDetailRequest.Open(quote.Id));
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
