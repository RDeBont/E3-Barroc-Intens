using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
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
    // Wat het offerteoverzicht meestuurt naar het offertescherm:
    // een bestaande offerte openen, of een nieuwe maken (eventueel met de klant al ingevuld).
    public class QuoteDetailRequest
    {
        public int? QuoteId { get; private set; }
        public int? CustomerId { get; private set; }

        public static QuoteDetailRequest Open(int quoteId) => new() { QuoteId = quoteId };
        public static QuoteDetailRequest New(int? customerId) => new() { CustomerId = customerId };
    }

    // Eén productregel op het offertescherm. Past het aantal aan, dan verandert het regeltotaal mee.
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
    public sealed partial class QuoteDetailPage : Page
    {
        private static readonly CultureInfo Dutch = new("nl-NL");

        private readonly ObservableCollection<QuoteLineRow> _lines = new();

        // null = nieuwe offerte die nog niet is opgeslagen
        private int? _quoteId;

        private bool _canEdit;

        public QuoteDetailPage()
        {
            InitializeComponent();
            linesListView.ItemsSource = _lines;
            _lines.CollectionChanged += (s, e) => UpdateTotals();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            var request = e.Parameter as QuoteDetailRequest ?? QuoteDetailRequest.New(null);
            _quoteId = request.QuoteId;

            // Alleen Sales (en de beheerder) mag offertes maken en aanpassen
            _canEdit = Permissions.HasRole(Role.Sales, Role.Admin);

            LoadChoices();

            if (_quoteId != null)
            {
                LoadQuote(_quoteId.Value);
            }
            else
            {
                titleTextBlock.Text = "Nieuwe offerte";
                quoteDatePicker.Date = DateTimeOffset.Now;
                SelectStatus(QuoteStatus.Draft);
                if (request.CustomerId != null)
                {
                    SelectCustomer(request.CustomerId.Value);
                }
            }

            ApplyEditRights();
            UpdateTotals();
        }

        // Vult de keuzelijsten voor klant en product
        private void LoadChoices()
        {
            using var db = new AppDbContext();

            customerComboBox.ItemsSource = db.Customers
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToList();

            productComboBox.ItemsSource = db.Products
                .Where(p => p.IsActive)
                .OrderBy(p => p.Category).ThenBy(p => p.Name)
                .ToList();
        }

        private void LoadQuote(int quoteId)
        {
            using var db = new AppDbContext();
            var quote = db.Contracts
                .Include(c => c.Customer)
                .Include(c => c.Lines).ThenInclude(l => l.Product)
                .FirstOrDefault(c => c.Id == quoteId);

            if (quote == null)
            {
                ShowError("Deze offerte bestaat niet (meer).");
                _canEdit = false;
                return;
            }

            titleTextBlock.Text = $"Offerte #{quote.QuoteNumber}";

            // Een inactieve klant staat niet in de lijst; voeg hem toe zodat de offerte hem toch toont
            var customers = (System.Collections.Generic.List<Customer>)customerComboBox.ItemsSource;
            if (customers.All(c => c.Id != quote.CustomerId))
            {
                customers.Add(quote.Customer);
                customerComboBox.ItemsSource = null;
                customerComboBox.ItemsSource = customers;
            }
            SelectCustomer(quote.CustomerId);

            quoteDatePicker.Date = quote.QuoteDate;
            SelectStatus(quote.Status);

            _lines.Clear();
            foreach (var line in quote.Lines)
            {
                AddRow(new QuoteLineRow(line.Product, line.Quantity, line.AgreedPrice, _canEdit));
            }
        }

        private void SelectCustomer(int customerId)
        {
            var customers = (System.Collections.Generic.List<Customer>)customerComboBox.ItemsSource;
            customerComboBox.SelectedItem = customers.FirstOrDefault(c => c.Id == customerId);
        }

        private void SelectStatus(QuoteStatus status)
        {
            statusComboBox.SelectedItem = statusComboBox.Items
                .OfType<ComboBoxItem>()
                .First(i => (string)i.Tag == status.ToString());
        }

        // Wie niet mag bewerken, ziet de offerte alleen
        private void ApplyEditRights()
        {
            customerComboBox.IsEnabled = _canEdit;
            quoteDatePicker.IsEnabled = _canEdit;
            statusComboBox.IsEnabled = _canEdit;
            newLineButton.Visibility = _canEdit ? Visibility.Visible : Visibility.Collapsed;
            saveButton.Visibility = _canEdit ? Visibility.Visible : Visibility.Collapsed;
        }

        private void AddRow(QuoteLineRow row)
        {
            row.PropertyChanged += (s, e) => UpdateTotals();
            _lines.Add(row);
        }

        // Toevoegen kan pas als er een product gekozen is
        private void productComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            addLineButton.IsEnabled = productComboBox.SelectedItem != null;
        }

        private void addLineButton_Click(object sender, RoutedEventArgs e)
        {
            HideMessage();

            if (productComboBox.SelectedItem is not Product product)
            {
                ShowError("Kies eerst een product.");
                return;
            }

            int quantity = double.IsNaN(addQuantityNumberBox.Value) || addQuantityNumberBox.Value < 1
                ? 1
                : (int)Math.Round(addQuantityNumberBox.Value);

            // Staat het product er al in? Dan komt het aantal erbij, geen tweede regel
            var existing = _lines.FirstOrDefault(l => l.Product.Id == product.Id);
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                AddRow(new QuoteLineRow(product, quantity, product.PriceExclVat, _canEdit));
            }

            productComboBox.SelectedItem = null;
            addQuantityNumberBox.Value = 1;
            newLineFlyout.Hide();
        }

        private void removeLineButton_Click(object sender, RoutedEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is QuoteLineRow row)
            {
                _lines.Remove(row);
            }
        }

        private void UpdateTotals()
        {
            monthlyTotalTextBlock.Text = _lines.Sum(l => l.LineTotal).ToString("C", Dutch);
            oneTimeTotalTextBlock.Text = $"Eenmalig: {_lines.Sum(l => l.OneTimeTotal).ToString("C", Dutch)} excl. btw";
            noLinesTextBlock.Visibility = _lines.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void saveButton_Click(object sender, RoutedEventArgs e)
        {
            HideMessage();

            if (!_canEdit)
            {
                return;
            }

            if (customerComboBox.SelectedItem is not Customer customer)
            {
                ShowError("Kies een klant.");
                return;
            }

            if (quoteDatePicker.Date == null)
            {
                ShowError("Kies een datum.");
                return;
            }

            if (_lines.Count == 0)
            {
                ShowError("Voeg minimaal één product toe.");
                return;
            }

            var user = Session.CurrentUser;
            if (user == null)
            {
                ShowError("Je bent niet (meer) ingelogd.");
                return;
            }

            var status = Enum.Parse<QuoteStatus>((string)((ComboBoxItem)statusComboBox.SelectedItem).Tag);

            using var db = new AppDbContext();

            Contract quote;
            if (_quoteId == null)
            {
                quote = new Contract { UserId = user.Id };
                db.Contracts.Add(quote);
            }
            else
            {
                var found = db.Contracts.Include(c => c.Lines).FirstOrDefault(c => c.Id == _quoteId);
                if (found == null)
                {
                    ShowError("Deze offerte bestaat niet (meer).");
                    return;
                }
                quote = found;

                // De regels worden opnieuw opgeslagen zoals ze nu op het scherm staan
                db.ContractLines.RemoveRange(quote.Lines);
                quote.Lines.Clear();
            }

            quote.CustomerId = customer.Id;
            quote.QuoteDate = quoteDatePicker.Date.Value.DateTime;
            quote.Status = status;

            foreach (var row in _lines)
            {
                quote.Lines.Add(new ContractLine
                {
                    ProductId = row.Product.Id,
                    Quantity = row.QuantityAsInt,
                    AgreedPrice = row.AgreedPrice
                });
            }

            db.SaveChanges();

            _quoteId = quote.Id;
            titleTextBlock.Text = $"Offerte #{quote.QuoteNumber}";
            ShowSuccess("Offerte opgeslagen.");
        }

        private void backButton_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
        }

        private void ShowError(string message)
        {
            messageTextBlock.Text = message;
            messageTextBlock.Foreground = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["BarrocFoutTekstBrush"];
            messageTextBlock.Visibility = Visibility.Visible;
        }

        private void ShowSuccess(string message)
        {
            messageTextBlock.Text = message;
            messageTextBlock.Foreground = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["BarrocSuccesTekstBrush"];
            messageTextBlock.Visibility = Visibility.Visible;
        }

        private void HideMessage()
        {
            messageTextBlock.Visibility = Visibility.Collapsed;
        }
    }
}
