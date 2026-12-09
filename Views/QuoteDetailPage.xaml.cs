using System;
using System.ComponentModel;
using System.Globalization;
using E3_Barroc_Intens.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace E3_Barroc_Intens.Views
{
    // Wat het offerteoverzicht meestuurt naar het offertescherm:
    // een bestaande offerte openen, of een nieuwe maken (eventueel met de klant al ingevuld).
    public class QuoteDetailRequest
    {
        public int? QuoteId { get; private set; }
        public int? CustomerId { get; private set; }

        public static QuoteDetailRequest Open(int quoteId) => new() { QuoteId = quoteId };
        public static QuoteDetailRequest New(int? customerId) => new() { CustomerId = customerId };
    }

    // Eén productregel op het offertescherm (de regels in linesListView gebruiken dit type).
    // Past het aantal aan, dan verandert het regeltotaal mee.
    public class QuoteLineRow : INotifyPropertyChanged
    {
        private static readonly CultureInfo Dutch = new("nl-NL");

        public QuoteLineRow(Product product, int quantity, decimal agreedPrice, bool canEdit)
        {
            Product = product;
            _quantity = quantity;
            AgreedPrice = agreedPrice;
            CanEdit = canEdit;
        }

        public Product Product { get; }
        public decimal AgreedPrice { get; }
        public bool CanEdit { get; }

        public string ProductName => Product.Name;
        public string UnitName => Product.UnitName;
        public string PriceText => AgreedPrice.ToString("C", Dutch);

        private double _quantity;

        // NumberBox werkt met double; leeg gemaakt (NaN) of kleiner dan 1 wordt 1
        public double Quantity
        {
            get => _quantity;
            set
            {
                double newValue = double.IsNaN(value) || value < 1 ? 1 : Math.Round(value);
                if (newValue == _quantity)
                {
                    return;
                }
                _quantity = newValue;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Quantity)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LineTotalText)));
            }
        }

        public int QuantityAsInt => (int)_quantity;

        public decimal LineTotal => QuantityAsInt * AgreedPrice;
        public decimal OneTimeTotal => QuantityAsInt * (Product.InstallationCost ?? 0);
        public string LineTotalText => LineTotal.ToString("C", Dutch);

        public event PropertyChangedEventHandler? PropertyChanged;
    }

    // Offertescherm (07), geschikt voor een 8-inch tablet.
    // De logica (laden, regels toevoegen, totalen, opslaan, rechten) volgt in het C#-ticket.
    public sealed partial class QuoteDetailPage : Page
    {
        public QuoteDetailPage()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            // e.Parameter is een QuoteDetailRequest:
            // QuoteId gevuld = bestaande offerte openen, anders een nieuwe (CustomerId = klant vooraf invullen).

            // TODO C#-ticket:
            // - customerComboBox en productComboBox vullen (actieve klanten / producten)
            // - bestaande offerte laden: titleTextBlock, klant, quoteDatePicker, statusComboBox (Tag = QuoteStatus) en de regels
            // - nieuwe offerte: datum vandaag, status Concept
            // - regels als ObservableCollection<QuoteLineRow> in linesListView.ItemsSource
            // - alleen Sales/Admin mag bewerken; anders velden uit en addLinePanel/actionsPanel verbergen
        }

        private void addLineButton_Click(object sender, RoutedEventArgs e)
        {
            // TODO C#-ticket: product uit productComboBox met aantal uit addQuantityNumberBox toevoegen
            // (staat het product er al in, dan het aantal ophogen) en de totalen bijwerken
        }

        private void removeLineButton_Click(object sender, RoutedEventArgs e)
        {
            // TODO C#-ticket: de regel uit ((FrameworkElement)sender).DataContext (QuoteLineRow) verwijderen
        }

        private void saveButton_Click(object sender, RoutedEventArgs e)
        {
            // TODO C#-ticket: controleren (klant, datum, minimaal één regel) en de offerte opslaan;
            // fouten en "Offerte opgeslagen." tonen in messageTextBlock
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
