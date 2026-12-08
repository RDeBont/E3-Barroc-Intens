using System;
using System.Collections.Generic;
using System.Linq;
using E3_Barroc_Intens.Data;
using E3_Barroc_Intens.Helpers;
using E3_Barroc_Intens.Models;
using E3_Barroc_Intens.Models.Enums;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace E3_Barroc_Intens.Views
{
    // Scherm 20, dialoog 'Voorraad wijzigen'.
    // Openen vanuit een pagina:
    //     var dialog = new StockMutationDialog(product) { XamlRoot = XamlRoot };
    //     var result = await dialog.ShowAsync();
    // result is ContentDialogResult.Primary als de wijziging is opgeslagen.
    public sealed partial class StockMutationDialog : ContentDialog
    {
        // Grootste aantal dat je in één keer bij of af kunt boeken
        private const int MaxQuantity = 100000;

        private readonly int _productId;

        // Voorraad toen de dialoog openging. Bij Opslaan wordt de voorraad opnieuw uit de database gehaald.
        private int _currentStock;

        public StockMutationDialog(Product product)
        {
            InitializeComponent();

            _productId = product.Id;
            _currentStock = product.Stock;

            productTextBox.Text = product.Name;
            currentStockTextBox.Text = _currentStock.ToString();
            newStockTextBox.Text = _currentStock.ToString();

            // Standaard vandaag, een datum in de toekomst kan niet
            mutationDatePicker.Date = DateTimeOffset.Now;
            mutationDatePicker.MaxDate = DateTimeOffset.Now;
        }

        // Nieuwe voorraad uitrekenen. Onder 0 komt er een melding en staat Opslaan uit.
        private void quantityNumberBox_ValueChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
        {
            HideError();
            IsPrimaryButtonEnabled = true;

            // Nog geen geldig aantal: de nieuwe voorraad is gelijk aan de huidige
            if (ReadQuantity(out int quantity) != null)
            {
                newStockTextBox.Text = _currentStock.ToString();
                return;
            }

            int newStock = _currentStock + quantity;
            newStockTextBox.Text = newStock.ToString();

            if (newStock < 0)
            {
                ShowError("De voorraad kan niet onder 0 komen.");
                IsPrimaryButtonEnabled = false;
            }
        }

        // StockMutation opslaan met datum, aantal en reden en de voorraad van het product aanpassen.
        // Bij een fout blijft de dialoog open (args.Cancel = true).
        private void ContentDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            // Alleen Inkoop en Admin mogen de voorraad wijzigen
            var user = Session.CurrentUser;
            if (user == null || !Permissions.HasRole(Role.Purchasing, Role.Admin))
            {
                ShowError("Je mag de voorraad niet wijzigen.");
                args.Cancel = true;
                return;
            }

            // Validatie
            var errors = new List<string>();

            string? quantityError = ReadQuantity(out int quantity);
            if (quantityError != null)
            {
                errors.Add(quantityError);
            }

            if (mutationDatePicker.Date == null)
            {
                errors.Add("Kies een datum.");
            }

            string reason = ReadReason();
            if (reason == "")
            {
                errors.Add("Kies of typ een reden.");
            }
            else if (reason.Length > 255)
            {
                errors.Add("De reden mag maximaal 255 tekens zijn.");
            }

            if (errors.Count > 0)
            {
                ShowError(string.Join("\n", errors));
                args.Cancel = true;
                return;
            }

            using var db = new AppDbContext();
            var product = db.Products.FirstOrDefault(p => p.Id == _productId);

            if (product == null)
            {
                ShowError("Dit product bestaat niet (meer).");
                args.Cancel = true;
                return;
            }

            // Opnieuw rekenen met de voorraad uit de database, iemand anders kan hem intussen gewijzigd hebben
            int newStock = product.Stock + quantity;

            if (newStock < 0)
            {
                _currentStock = product.Stock;
                currentStockTextBox.Text = _currentStock.ToString();
                newStockTextBox.Text = newStock.ToString();

                ShowError("De voorraad kan niet onder 0 komen.");
                IsPrimaryButtonEnabled = false;
                args.Cancel = true;
                return;
            }

            product.Stock = newStock;

            db.StockMutations.Add(new StockMutation
            {
                ProductId = product.Id,
                UserId = user.Id,
                MutationDate = mutationDatePicker.Date!.Value.Date,
                Quantity = quantity,
                Reason = reason
            });

            // De nieuwe voorraad en de wijziging worden samen opgeslagen (alles of niets)
            db.SaveChanges();
        }

        // Leest het aantal uit het invoerveld. Geeft een foutmelding terug als het aantal niet klopt, anders null.
        private string? ReadQuantity(out int quantity)
        {
            quantity = 0;
            double value = quantityNumberBox.Value;

            // Een leeg veld geeft NaN
            if (double.IsNaN(value))
            {
                return "Vul een aantal in.";
            }

            if (value != Math.Floor(value))
            {
                return "Vul een heel aantal in.";
            }

            if (value == 0)
            {
                return "Het aantal mag niet 0 zijn.";
            }

            if (Math.Abs(value) > MaxQuantity)
            {
                return $"Vul een aantal tussen -{MaxQuantity} en {MaxQuantity} in.";
            }

            quantity = (int)value;
            return null;
        }

        // Een gekozen of zelf getypte reden
        private string ReadReason()
        {
            string reason = reasonComboBox.Text?.Trim() ?? "";

            if (reason == "" && reasonComboBox.SelectedItem is string selectedReason)
            {
                reason = selectedReason;
            }

            return reason;
        }

        private void ShowError(string message)
        {
            dialogMessageTextBlock.Text = message;
            dialogMessageTextBlock.Visibility = Visibility.Visible;
        }

        private void HideError()
        {
            dialogMessageTextBlock.Visibility = Visibility.Collapsed;
        }
    }
}
