using System.Linq;
using E3_Barroc_Intens.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace E3_Barroc_Intens.Views
{
    public sealed partial class QuotesPage : Page
    {
        // !! Id van de klant waarvan we de offertes tonen. Komt mee vanuit het klantscherm.
        private int _customerId;

        public QuotesPage()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            // !! Het klantscherm stuurt het klant-Id mee: Frame.Navigate(typeof(QuotesPage), _customerId)
            _customerId = (int)e.Parameter;

            ShowCustomerName();
            LoadQuotes();
        }

        // !! Zet de naam van de klant in de titel, bijv. "Offertes van Hotel Zuid"
        private void ShowCustomerName()
        {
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

            // !! Alleen de offertes van deze klant, met de regels + producten (nodig voor de bedragen)
            var list = db.Contracts
                .Include(c => c.Lines).ThenInclude(l => l.Product)
                .Where(c => c.CustomerId == _customerId)
                .OrderByDescending(c => c.QuoteDate)
                .ToList();

            quotesListView.ItemsSource = list;

            noQuotesTextBlock.Visibility = list.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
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
