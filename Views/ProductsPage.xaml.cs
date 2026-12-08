using System;
using System.Collections.Generic;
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
    // Scherm 18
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
            UpdateLowStockInfoBar();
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

            // Na het opnieuw laden is er geen product meer gekozen
            changeStockButton.IsEnabled = productsListView.SelectedItem is Product;
        }

        // Melding bij lage voorraad, zoals in het ontwerp: "Lage voorraad: Waterfilter (1), Electrische pomp (2)".
        // Alle actieve producten met 1 of 2 stuks (zie Product.IsLowStock), los van zoeken en filters.
        // Bij 0 staat het product niet in de melding, maar heeft het in de lijst het label 'Uit voorraad'.
        // Vanaf 3 stuks staat het product er niet meer in, en zonder producten verdwijnt de melding.
        private void UpdateLowStockInfoBar()
        {
            using var db = new AppDbContext();

            var lowStockProducts = db.Products
                .Where(p => p.IsActive && p.Stock > 0 && p.Stock < Product.LowStockThreshold)
                .OrderBy(p => p.Stock)
                .ThenBy(p => p.Name)
                .ToList();

            if (lowStockProducts.Count == 0)
            {
                lowStockInfoBar.IsOpen = false;
                return;
            }

            lowStockInfoBar.Message = string.Join(", ", lowStockProducts.Select(p => $"{p.Name} ({p.Stock})"));
            lowStockInfoBar.IsOpen = true;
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

        // 'Voorraad wijzigen' kan pas als er een product gekozen is
        private void productsListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            changeStockButton.IsEnabled = productsListView.SelectedItem is Product;
        }

        // Dialoog openen voor het gekozen product
        private async void changeStockButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_canEdit || productsListView.SelectedItem is not Product product)
            {
                return;
            }

            var dialog = new StockMutationDialog(product) { XamlRoot = XamlRoot };
            var result = await dialog.ShowAsync();

            // Primary = opgeslagen. Lijst en melding opnieuw laden en het product gekozen laten.
            if (result == ContentDialogResult.Primary)
            {
                LoadProducts();
                UpdateLowStockInfoBar();

                if (productsListView.ItemsSource is List<Product> products)
                {
                    productsListView.SelectedItem = products.FirstOrDefault(p => p.Id == product.Id);
                }
            }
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
