using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using E3_Barroc_Intens.Data;
using E3_Barroc_Intens.Helpers;
using E3_Barroc_Intens.Models;
using E3_Barroc_Intens.Models.Enums;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;

namespace E3_Barroc_Intens.Views
{
    // Scherm 19
    public sealed partial class ProductDetailPage : Page
    {
        // 0 = nieuw product
        private int _productId;
        private bool _canEdit;

        public ProductDetailPage()
        {
            InitializeComponent();
        }

        // Vanuit het overzicht komt het Id van het product mee. Bij 'Nieuw product' komt er niets mee.
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            // Alleen Inkoop mag wijzigen, Sales mag alleen bekijken
            _canEdit = Permissions.HasRole(Role.Purchasing);

            if (e.Parameter is int productId)
            {
                _productId = productId;
                LoadProduct();
            }
            else
            {
                _productId = 0;
                titleTextBlock.Text = "Nieuw product";
                vatPercentageTextBox.Text = "21";
            }

            ApplyPermissions();
        }

        private void ApplyPermissions()
        {
            productCodeTextBox.IsReadOnly = !_canEdit;
            nameTextBox.IsReadOnly = !_canEdit;
            brandTextBox.IsReadOnly = !_canEdit;
            priceExclVatTextBox.IsReadOnly = !_canEdit;
            vatPercentageTextBox.IsReadOnly = !_canEdit;
            installationCostTextBox.IsReadOnly = !_canEdit;
            descriptionTextBox.IsReadOnly = !_canEdit;
            categoryComboBox.IsEnabled = _canEdit;
            unitComboBox.IsEnabled = _canEdit;
            isActiveCheckBox.IsEnabled = _canEdit;

            if (_canEdit)
            {
                saveButton.Visibility = Visibility.Visible;
                inactiveInfoBorder.Visibility = Visibility.Visible;
                cancelButton.Content = "Annuleren";
            }
            else
            {
                saveButton.Visibility = Visibility.Collapsed;
                inactiveInfoBorder.Visibility = Visibility.Collapsed;
                cancelButton.Content = "Terug";
            }
        }

        private void LoadProduct()
        {
            using var db = new AppDbContext();
            var product = db.Products.FirstOrDefault(p => p.Id == _productId);

            if (product == null)
            {
                ShowError("Dit product bestaat niet (meer).");
                return;
            }

            titleTextBlock.Text = _canEdit ? "Product wijzigen" : "Product bekijken";

            productCodeTextBox.Text = product.ProductCode;
            nameTextBox.Text = product.Name;
            brandTextBox.Text = product.Brand ?? "";
            SelectByTag(categoryComboBox, product.Category.ToString());
            SelectByTag(unitComboBox, product.Unit);
            priceExclVatTextBox.Text = product.PriceExclVat.ToString("0.00");
            vatPercentageTextBox.Text = product.VatPercentage.ToString("0.##");
            installationCostTextBox.Text = product.InstallationCost?.ToString("0.00") ?? "";
            stockTextBox.Text = product.Stock.ToString();
            descriptionTextBox.Text = product.Description ?? "";
            isActiveCheckBox.IsChecked = product.IsActive;
        }

        // Terug naar ProductsPage zonder op te slaan
        private void cancelButton_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
        }

        private void saveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_canEdit)
            {
                return;
            }

            using var db = new AppDbContext();
            Product? product;

            if (_productId == 0)
            {
                product = new Product();
            }
            else
            {
                product = db.Products.FirstOrDefault(p => p.Id == _productId);
                if (product == null)
                {
                    ShowError("Dit product bestaat niet (meer).");
                    return;
                }
            }

            product.ProductCode = productCodeTextBox.Text.Trim();
            product.Name = nameTextBox.Text.Trim();
            product.Brand = brandTextBox.Text.Trim();
            product.Description = descriptionTextBox.Text.Trim();
            product.IsActive = isActiveCheckBox.IsChecked == true;

            // Validatie
            var errors = new List<string>();

            if (product.ProductCode == "")
            {
                errors.Add("Vul een productcode in.");
            }

            if (product.Name == "")
            {
                errors.Add("Vul een naam in.");
            }

            // Tag is de naam uit de enum
            if (categoryComboBox.SelectedItem is ComboBoxItem selectedCategory)
            {
                product.Category = Enum.Parse<ProductCategory>((string)selectedCategory.Tag);
            }
            else
            {
                errors.Add("Kies een productgroep.");
            }

            // Tag is de tekst die in de database staat, bijv. "per month"
            if (unitComboBox.SelectedItem is ComboBoxItem selectedUnit)
            {
                product.Unit = (string)selectedUnit.Tag;
            }
            else
            {
                errors.Add("Kies een eenheid.");
            }

            if (TryParseAmount(priceExclVatTextBox.Text, out decimal price))
            {
                product.PriceExclVat = price;
            }
            else
            {
                errors.Add("Vul een geldige prijs in.");
            }

            if (TryParseAmount(vatPercentageTextBox.Text, out decimal vatPercentage) && vatPercentage <= 100)
            {
                product.VatPercentage = vatPercentage;
            }
            else
            {
                errors.Add("Vul een geldig btw-percentage in.");
            }

            // Installatiekosten mogen leeg blijven, bijvoorbeeld bij koffiebonen
            if (installationCostTextBox.Text.Trim() == "")
            {
                product.InstallationCost = null;
            }
            else if (TryParseAmount(installationCostTextBox.Text, out decimal installationCost))
            {
                product.InstallationCost = installationCost;
            }
            else
            {
                errors.Add("Vul geldige installatiekosten in of laat het veld leeg.");
            }

            // Productcode moet uniek zijn
            if (db.Products.Any(p => p.ProductCode == product.ProductCode && p.Id != _productId))
            {
                errors.Add("Deze productcode bestaat al.");
            }

            if (errors.Count > 0)
            {
                ShowError(string.Join(" ", errors));
                return;
            }

            if (_productId == 0)
            {
                db.Products.Add(product);
            }

            db.SaveChanges();

            // Na het eerste opslaan is het een bestaand product
            if (_productId == 0)
            {
                _productId = product.Id;
                titleTextBlock.Text = "Product wijzigen";
            }

            ShowSuccess("Opgeslagen.");
        }

        // Zet de combobox op het item met deze Tag
        private static void SelectByTag(ComboBox comboBox, string tag)
        {
            comboBox.SelectedItem = comboBox.Items
                .Cast<ComboBoxItem>()
                .FirstOrDefault(item => (string)item.Tag == tag);
        }

        // "499,50" en "499.50" mogen allebei
        private static bool TryParseAmount(string text, out decimal amount)
        {
            return decimal.TryParse(text.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out amount);
        }

        private void ShowError(string message)
        {
            messageTextBlock.Foreground = (Brush)Application.Current.Resources["BarrocFoutTekstBrush"];
            messageTextBlock.Text = message;
        }

        private void ShowSuccess(string message)
        {
            messageTextBlock.Foreground = (Brush)Application.Current.Resources["BarrocSuccesTekstBrush"];
            messageTextBlock.Text = message;
        }
    }
}
