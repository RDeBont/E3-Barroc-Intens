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
    public sealed partial class CustomersPage : Page
    {
        // Gekozen filter: "All", "Prospects" of "Customers" (staat in de Tag van de knop)
        private string _filter = "All";

        // Gekozen BKR-filter: "All", "NotChecked" of "Checked" (staat in de Tag van de knop)
        private string _bkrFilter = "All";

        private bool _canEdit;

        public CustomersPage()
        {
            InitializeComponent();
        }

        // Elke keer als je op deze pagina komt, wordt de lijst opnieuw uit de database gehaald
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            // Check of de gebruiker de rol Sales heeft, zodat hij/zij nieuwe prospects kan toevoegen
            _canEdit = Permissions.HasRole(Role.Sales, Role.
                Admin);

            if (_canEdit)
            {
                newIntakeButton.Visibility = Visibility.Visible;
            }
            else
            {
                newIntakeButton.Visibility = Visibility.Collapsed;
            }

            LoadCustomers();
        }

        private void LoadCustomers()
        {
            using var db = new AppDbContext();

            // Zoeken op naam
            var customers = db.Customers.Where(c => c.Name.Contains(searchTextBox.Text));

            // Filteren op prospect of klant
            if (_filter == "Prospects")
            {
                customers = customers.Where(c => !c.IsCustomer);
            }
            else if (_filter == "Customers")
            {
                customers = customers.Where(c => c.IsCustomer);
            }

            // Filteren op BKR-controle
            if (_bkrFilter == "NotChecked")
            {
                customers = customers.Where(c => !c.BkrChecked);
            }
            else if (_bkrFilter == "Checked")
            {
                customers = customers.Where(c => c.BkrChecked);
            }

            var list = customers.OrderBy(c => c.Name).ToList();
            customersListView.ItemsSource = list;

            noCustomersTextBlock.Visibility = list.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void searchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadCustomers();
        }

        // Alle drie de filterknoppen gebruiken deze methode
        private void filterButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedButton = (Button)sender;
            _filter = (string)selectedButton.Tag;

            // De gekozen knop wordt donker, de andere twee wit
            allButton.Style = (Style)Resources["SegmentButtonStyle"];
            prospectsButton.Style = (Style)Resources["SegmentButtonStyle"];
            customersButton.Style = (Style)Resources["SegmentButtonStyle"];
            selectedButton.Style = (Style)Resources["SegmentButtonActiveStyle"];

            LoadCustomers();
        }

        // Alle drie de BKR-filterknoppen gebruiken deze methode
        private void bkrFilterButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedButton = (Button)sender;
            _bkrFilter = (string)selectedButton.Tag;

            // De gekozen knop wordt donker, de andere twee wit
            bkrAllButton.Style = (Style)Resources["SegmentButtonStyle"];
            bkrNotCheckedButton.Style = (Style)Resources["SegmentButtonStyle"];
            bkrCheckedButton.Style = (Style)Resources["SegmentButtonStyle"];
            selectedButton.Style = (Style)Resources["SegmentButtonActiveStyle"];

            LoadCustomers();
        }

        private void newIntakeButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_canEdit)
            {
                return;
            }

            // Zonder Id opent het klantscherm leeg, voor een nieuwe prospect
            Frame.Navigate(typeof(CustomerDetailPage));
        }

        private void customersListView_ItemClick(object sender, ItemClickEventArgs e)
        {
            var customer = (Customer)e.ClickedItem;
            Frame.Navigate(typeof(CustomerDetailPage), customer.Id);
        }
    }
}