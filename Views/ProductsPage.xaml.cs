using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace E3_Barroc_Intens.Views
{
    // Scherm 18. De lege methodes hieronder vul je in bij S1-16 en S1-17.
    public sealed partial class ProductsPage : Page
    {
        public ProductsPage()
        {
            InitializeComponent();
        }

        // S1-16: lijst opnieuw laden met de zoektekst
        private void searchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
        }

        // S1-16: lijst opnieuw laden met de gekozen productgroep (Tag)
        private void categoryFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }

        // S1-16: Alle, Leverbaar en Uit voorraad gebruiken deze methode (Tag)
        private void filterButton_Click(object sender, RoutedEventArgs e)
        {
        }

        // S1-17: dialoog openen voor het geselecteerde product
        private void changeStockButton_Click(object sender, RoutedEventArgs e)
        {
        }

        // S1-16: naar ProductDetailPage zonder Id
        private void newProductButton_Click(object sender, RoutedEventArgs e)
        {
        }

        // S1-16: geselecteerd product openen in ProductDetailPage
        private void productsListView_DoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
        {
        }
    }
}
