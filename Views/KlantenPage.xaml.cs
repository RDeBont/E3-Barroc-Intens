using System.Linq;
using E3_Barroc_Intens.Data;
using E3_Barroc_Intens.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace E3_Barroc_Intens.Views
{
    public sealed partial class KlantenPage : Page
    {
        // SG - Welke filterknop is gekozen: "Alle", "Prospects" of "Klanten"
        private string _filter = "Alle";

        public KlantenPage()
        {
            InitializeComponent();
        }

        // SG - Elke keer als je op deze pagina komt, wordt de lijst opnieuw uit de database gehaald
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            LaadKlanten();
        }

        private void LaadKlanten()
        {
            using var db = new AppDbContext();

            // SG - Zoeken op naam
            var klanten = db.Klanten.Where(k => k.Naam.Contains(zoekTextBox.Text));

            // SG - Filteren op prospect of klant
            if (_filter == "Prospects")
            {
                klanten = klanten.Where(k => !k.IsKlant);
            }
            else if (_filter == "Klanten")
            {
                klanten = klanten.Where(k => k.IsKlant);
            }

            var lijst = klanten.OrderBy(k => k.Naam).ToList();
            klantenListView.ItemsSource = lijst;

            geenKlantenTextBlock.Visibility = lijst.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void zoekTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LaadKlanten();
        }

        // SG - Alle drie de filterknoppen gebruiken deze methode. De tekst op de knop is het gekozen filter.
        private void filterButton_Click(object sender, RoutedEventArgs e)
        {
            var gekozenButton = (Button)sender;
            _filter = (string)gekozenButton.Content;

            // SG - De gekozen knop wordt donker, de andere twee wit
            alleButton.Style = (Style)Resources["SegmentKnopStyle"];
            prospectsButton.Style = (Style)Resources["SegmentKnopStyle"];
            klantenButton.Style = (Style)Resources["SegmentKnopStyle"];
            gekozenButton.Style = (Style)Resources["SegmentKnopActiefStyle"];

            LaadKlanten();
        }

        private void nieuweIntakeButton_Click(object sender, RoutedEventArgs e)
        {
            // SG  Zonder klant-Id opent het klantscherm leeg, voor een nieuwe prospect
            Frame.Navigate(typeof(KlantDetailPage));
        }

        private void klantenListView_ItemClick(object sender, ItemClickEventArgs e)
        {
            var klant = (Klant)e.ClickedItem;
            Frame.Navigate(typeof(KlantDetailPage), klant.Id);
        }
    }
}
