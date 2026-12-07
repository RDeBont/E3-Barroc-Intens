using System;
using System.Linq;
using E3_Barroc_Intens.Data;
using E3_Barroc_Intens.Helpers;
using E3_Barroc_Intens.Models;
using E3_Barroc_Intens.Models.Enums;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Navigation;

namespace E3_Barroc_Intens.Views
{
    // Scherm 18. changeStockButton_Click vul je in bij S1-17.
    public sealed partial class ProductsPage : Page
    {
        // Gekozen filter: "All", "Available" of "OutOfStock" (staat in de Tag van de knop)
        private string _stockFilter = "All";

        private bool _canEdit;

        public ProductsPage()
        {
            InitializeComponent();
        }

        // Elke keer als je op deze pagina komt, wordt de lijst opnieuw uit de database gehaald
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            // Alleen Inkoop mag producten aanmaken en wijzigen, Sales mag ze alleen bekijken
            _canEdit = Permissions.HasRole(Role.Purchasing, Role.Admin);

            if (_canEdit)
            {
                newProductButton.Visibility = Visibility.Visible;
                changeStockButton.Visibility = Visibility.Visible;
            }
            else
            {
                newProductButton.Visibility = Visibility.Collapsed;
                changeStockButton.Visibility = Visibility.Collapsed;
            }

            LoadProducts();
        }

        private void LoadProducts()
        {
            using var db = new AppDbContext();

            // Zoeken op naam, merk of omschrijving
            string search = searchTextBox.Text.Trim();
            var products = db.Products.Where(p => p.Name.Contains(search)
                || (p.Brand != null && p.Brand.Contains(search))
                || (p.Description != null && p.Description.Contains(search)));

            // Filter op productgroep, Tag is de naam uit de enum
            if (categoryFilterComboBox.SelectedItem is ComboBoxItem selectedItem && (string)selectedItem.Tag != "All")
            {
                var category = Enum.Parse<ProductCategory>((string)selectedItem.Tag);
                products = products.Where(p => p.Category == category);
            }

            var list = products.OrderBy(p => p.Name).ToList();

            // Filter op voorraadstatus, met dezelfde regels als het statuslabel (zie Product.cs)
            if (_stockFilter == "Available")
            {
                list = list.Where(p => p.IsAvailable).ToList();
            }
            else if (_stockFilter == "OutOfStock")
            {
                list = list.Where(p => p.IsOutOfStock).ToList();
            }

            productsListView.ItemsSource = list;

            noProductsTextBlock.Visibility = list.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void searchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadProducts();
        }

        private void categoryFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (productsListView == null)
            {
                return;
            }

            LoadProducts();
        }

        // Alle, Leverbaar en Uit voorraad gebruiken deze methode
        private void filterButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedButton = (Button)sender;
            _stockFilter = (string)selectedButton.Tag;

            // De gekozen knop wordt donker, de andere twee wit
            allButton.Style = (Style)Resources["SegmentButtonStyle"];
            availableButton.Style = (Style)Resources["SegmentButtonStyle"];
            outOfStockButton.Style = (Style)Resources["SegmentButtonStyle"];
            selectedButton.Style = (Style)Resources["SegmentButtonActiveStyle"];

            LoadProducts();
        }

        // S1-17: dialoog openen voor het geselecteerde product
        private void changeStockButton_Click(object sender, RoutedEventArgs e)
        {
        }

        private void newProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_canEdit)
            {
                return;
            }

            // Zonder Id opent het productscherm leeg, voor een nieuw product
            Frame.Navigate(typeof(ProductDetailPage));
        }

        private void productsListView_DoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
        {
            if (productsListView.SelectedItem is Product product)
            {
                Frame.Navigate(typeof(ProductDetailPage), product.Id);
            }
        }
    }
}
