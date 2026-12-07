using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using E3_Barroc_Intens.Data;
using E3_Barroc_Intens.Helpers;
using E3_Barroc_Intens.Models;
using E3_Barroc_Intens.Models.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;

namespace E3_Barroc_Intens.Views
{
    public sealed partial class CustomerDetailPage : Page
    {
        private int _customerId;
        private bool _dialogOpen;
        private bool _canEdit;
        private bool _canCheckBkr;

        private bool _canSeeQuotes;

        public CustomerDetailPage()
        {
            InitializeComponent();
        }

        // Vanuit het overzicht komt het Id van de aangeklikte klant mee. Bij 'Nieuwe intake' komt er niets mee.
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            _canEdit = Permissions.HasRole(Role.Sales, Role.Admin);
            _canCheckBkr = Permissions.HasRole(Role.Finance, Role.Admin);
            _canSeeQuotes = Permissions.HasRole(Role.Sales, Role.Admin);

            if (e.Parameter == null)
            {
                StartNewIntake();
            }
            else
            {
                _customerId = (int)e.Parameter;
                LoadCustomer();
            }

            ApplyPermissions();
        }

        private void ApplyPermissions()
        {
            nameTextBox.IsReadOnly = !_canEdit;
            phoneTextBox.IsReadOnly = !_canEdit;
            emailTextBox.IsReadOnly = !_canEdit;
            visitStreetTextBox.IsReadOnly = !_canEdit;
            visitPostalCodeTextBox.IsReadOnly = !_canEdit;
            visitCityTextBox.IsReadOnly = !_canEdit;
            invoiceStreetTextBox.IsReadOnly = !_canEdit;
            invoicePostalCodeTextBox.IsReadOnly = !_canEdit;
            invoiceCityTextBox.IsReadOnly = !_canEdit;
            sameAsVisitAddressCheckBox.IsEnabled = _canEdit;

            if (_canEdit)
            {
                saveButton.Visibility = Visibility.Visible;
                noteTextBox.Visibility = Visibility.Visible;
                addNoteButton.Visibility = Visibility.Visible;
               
            }
            else
            {
                saveButton.Visibility = Visibility.Collapsed;
                noteTextBox.Visibility = Visibility.Collapsed;
                addNoteButton.Visibility = Visibility.Collapsed;
                activeButton.Visibility = Visibility.Collapsed;
                convertButton.Visibility = Visibility.Collapsed;
               
            }

            if (_canCheckBkr)
            {
                bkrRegisterButton.Visibility = Visibility.Visible;
            }
            else
            {
                bkrRegisterButton.Visibility = Visibility.Collapsed;
            }

            if (_canSeeQuotes)
            {
                quotesButton.Visibility = Visibility.Visible;
            }
            else
            {
                quotesButton.Visibility = Visibility.Collapsed;
            }
        }

        private void StartNewIntake()
        {
            _customerId = 0;
            titleTextBlock.Text = "Nieuwe intake";
            customerNumberTextBox.Text = "—";

            // Notities, BKR en koppelingen kunnen pas als de prospect is opgeslagen
            bkrRegisterButton.IsEnabled = false;
            rightColumnScrollViewer.IsEnabled = false;
        }

        private void LoadCustomer()
        {
            using var db = new AppDbContext();
            var customer = db.Customers
                .Include(c => c.BkrCheckedBy)
                .Include(c => c.Contracts)
                .FirstOrDefault(c => c.Id == _customerId);

            if (customer == null)
            {
                ShowError("Deze klant bestaat niet (meer).");
                return;
            }

            titleTextBlock.Text = customer.Name;
            nameTextBox.Text = customer.Name;
            customerNumberTextBox.Text = customer.CustomerNumber ?? "—";
            phoneTextBox.Text = customer.Phone ?? "";
            emailTextBox.Text = customer.Email ?? "";

            // Straat en huisnummer staan in de database apart, op het scherm in één veld
            visitStreetTextBox.Text = $"{customer.VisitStreet} {customer.VisitHouseNumber}".Trim();
            visitPostalCodeTextBox.Text = customer.VisitPostalCode ?? "";
            visitCityTextBox.Text = customer.VisitCity ?? "";

            invoiceStreetTextBox.Text = $"{customer.InvoiceStreet} {customer.InvoiceHouseNumber}".Trim();
            invoicePostalCodeTextBox.Text = customer.InvoicePostalCode ?? "";
            invoiceCityTextBox.Text = customer.InvoiceCity ?? "";

            // Het vinkje staat niet in de database: het staat aan als beide adressen gelijk zijn
            bool addressesEqual = visitStreetTextBox.Text == invoiceStreetTextBox.Text
                && visitPostalCodeTextBox.Text == invoicePostalCodeTextBox.Text
                && visitCityTextBox.Text == invoiceCityTextBox.Text;
            sameAsVisitAddressCheckBox.IsChecked = addressesEqual;
            invoiceAddressGrid.Visibility = addressesEqual ? Visibility.Collapsed : Visibility.Visible;

            ShowBkr(customer.BkrChecked, customer.BkrCheckedAt, customer.BkrCheckedBy?.Name);
            ShowButtons(customer);

            contractsButton.Content = $"Contracten ({customer.Contracts.Count})";

            LoadNotes();
        }

        private void LoadNotes()
        {
            using var db = new AppDbContext();
            var notes = db.Notes
                .Include(n => n.User)
                .Where(n => n.CustomerId == _customerId)
                .OrderByDescending(n => n.CreatedAt)
                .ToList();

            notesListView.ItemsSource = notes;
            noNotesTextBlock.Visibility = notes.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        // Groen blok met datum en medewerker, of geel blok met de knop 'Vastleggen'
        private void ShowBkr(bool isChecked, DateTime? checkedAt, string? checkedBy)
        {
            if (isChecked)
            {
                bkrCheckedRun.Text = $"uitgevoerd op {checkedAt:dd-MM-yyyy} door {ShortName(checkedBy ?? "")}";
                bkrCheckedBorder.Visibility = Visibility.Visible;
                bkrNotCheckedBorder.Visibility = Visibility.Collapsed;
            }
            else
            {
                bkrCheckedBorder.Visibility = Visibility.Collapsed;
                bkrNotCheckedBorder.Visibility = Visibility.Visible;
            }
        }

        // De knoppen onderaan hangen af van de klant: alleen een prospect kan klant worden
        private void ShowButtons(Customer customer)
        {
            if (!_canEdit)
            {
                activeButton.Visibility = Visibility.Collapsed;
                convertButton.Visibility = Visibility.Collapsed;
                return;
            }

            activeButton.Content = customer.IsActive ? "Inactief maken" : "Actief maken";
            activeButton.Visibility = Visibility.Visible;
            convertButton.Visibility = customer.IsCustomer ? Visibility.Collapsed : Visibility.Visible;
        }

        private void sameAsVisitAddressCheckBox_Click(object sender, RoutedEventArgs e)
        {
            invoiceAddressGrid.Visibility = sameAsVisitAddressCheckBox.IsChecked == true
                ? Visibility.Collapsed
                : Visibility.Visible;
        }

        private void saveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_canEdit)
            {
                return;
            }

            // Bij het vinkje is het factuuradres hetzelfde als het bezoekadres
            if (sameAsVisitAddressCheckBox.IsChecked == true)
            {
                invoiceStreetTextBox.Text = visitStreetTextBox.Text;
                invoicePostalCodeTextBox.Text = visitPostalCodeTextBox.Text;
                invoiceCityTextBox.Text = visitCityTextBox.Text;
            }

            // Validatie
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                errors.Add("Vul een naam in.");
            }

            if (emailTextBox.Text != "" && (!emailTextBox.Text.Contains("@") || !emailTextBox.Text.Contains(".")))
            {
                errors.Add("Het e-mailadres is ongeldig.");
            }

            if (HouseNumber(visitStreetTextBox.Text).Length > 10 || HouseNumber(invoiceStreetTextBox.Text).Length > 10)
            {
                errors.Add("Een huisnummer mag maximaal 10 tekens zijn.");
            }

            if (errors.Count > 0)
            {
                ShowError(string.Join(" ", errors));
                return;
            }

            using var db = new AppDbContext();
            Customer? customer;

            if (_customerId == 0)
            {
                // Nieuwe intake: een nieuwe prospect aanmaken
                customer = new Customer { IsCustomer = false, IsActive = true };
                db.Customers.Add(customer);
            }
            else
            {
                customer = db.Customers.FirstOrDefault(c => c.Id == _customerId);
                if (customer == null)
                {
                    ShowError("Deze klant bestaat niet (meer).");
                    return;
                }
            }

            customer.Name = nameTextBox.Text.Trim();
            customer.Phone = phoneTextBox.Text.Trim();
            customer.Email = emailTextBox.Text.Trim();

            customer.VisitStreet = Street(visitStreetTextBox.Text);
            customer.VisitHouseNumber = HouseNumber(visitStreetTextBox.Text);
            customer.VisitPostalCode = visitPostalCodeTextBox.Text.Trim();
            customer.VisitCity = visitCityTextBox.Text.Trim();

            customer.InvoiceStreet = Street(invoiceStreetTextBox.Text);
            customer.InvoiceHouseNumber = HouseNumber(invoiceStreetTextBox.Text);
            customer.InvoicePostalCode = invoicePostalCodeTextBox.Text.Trim();
            customer.InvoiceCity = invoiceCityTextBox.Text.Trim();

            db.SaveChanges();

            // Na het eerste opslaan heeft de prospect een Id, dan kan de rest ook
            if (_customerId == 0)
            {
                _customerId = customer.Id;
                bkrRegisterButton.IsEnabled = true;
                rightColumnScrollViewer.IsEnabled = true;
                ShowButtons(customer);
            }

            titleTextBlock.Text = customer.Name;
            ShowSuccess("Opgeslagen.");
        }

        private void addNoteButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_canEdit)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(noteTextBox.Text))
            {
                ShowError("Typ eerst een notitie.");
                return;
            }

            if (Session.CurrentUser == null)
            {
                ShowError("Er is geen medewerker ingelogd.");
                return;
            }

            using var db = new AppDbContext();
            var note = new Note
            {
                CustomerId = _customerId,
                UserId = Session.CurrentUser.Id,
                CreatedAt = DateTime.Now,
                Text = noteTextBox.Text.Trim()
            };
            db.Notes.Add(note);
            db.SaveChanges();

            noteTextBox.Text = "";
            LoadNotes();
            ShowSuccess("Notitie toegevoegd.");
        }

        private async void bkrRegisterButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_canCheckBkr)
            {
                return;
            }

            bool confirmed = await AskConfirmation("BKR-controle vastleggen",
                $"Wil je vastleggen dat de BKR-controle voor {titleTextBlock.Text} vandaag door jou is uitgevoerd?",
                "Vastleggen");
            if (!confirmed)
            {
                return;
            }

            if (Session.CurrentUser == null)
            {
                ShowError("Er is geen medewerker ingelogd.");
                return;
            }

            using var db = new AppDbContext();
            var customer = db.Customers.FirstOrDefault(c => c.Id == _customerId);
            if (customer == null)
            {
                ShowError("Deze klant bestaat niet (meer).");
                return;
            }

            customer.BkrChecked = true;
            customer.BkrCheckedAt = DateTime.Today;
            customer.BkrCheckedById = Session.CurrentUser.Id;
            db.SaveChanges();

            ShowBkr(true, customer.BkrCheckedAt, Session.CurrentUser.Name);
            ShowSuccess("BKR-controle vastgelegd.");
        }

        private async void convertButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_canEdit)
            {
                return;
            }

            bool confirmed = await AskConfirmation("Omzetten naar klant",
                $"Wil je {titleTextBlock.Text} omzetten naar klant? Er wordt dan een klantnummer toegekend.",
                "Omzetten");
            if (!confirmed)
            {
                return;
            }

            using var db = new AppDbContext();
            var customer = db.Customers.FirstOrDefault(c => c.Id == _customerId);
            if (customer == null)
            {
                ShowError("Deze klant bestaat niet (meer).");
                return;
            }

            // Businessregel: een prospect wordt pas klant als de BKR-controle is uitgevoerd
            if (!customer.BkrChecked)
            {
                ShowError("Voer eerst de BKR-controle uit.");
                return;
            }

            // Het nieuwe klantnummer is het hoogste bestaande klantnummer + 1
            var customerNumbers = db.Customers
                .Where(c => c.CustomerNumber != null)
                .Select(c => c.CustomerNumber)
                .ToList();

            int highestNumber = 0;
            foreach (var customerNumber in customerNumbers)
            {
                if (int.TryParse(customerNumber, out int number) && number > highestNumber)
                {
                    highestNumber = number;
                }
            }

            customer.IsCustomer = true;
            customer.CustomerNumber = (highestNumber + 1).ToString();
            db.SaveChanges();

            customerNumberTextBox.Text = customer.CustomerNumber;
            ShowButtons(customer);
            ShowSuccess("Omgezet naar klant.");
        }

        private async void activeButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_canEdit)
            {
                return;
            }

            string buttonText = (string)activeButton.Content;
            bool confirmed = await AskConfirmation(buttonText, $"Wil je {titleTextBlock.Text} {buttonText.ToLower()}?", buttonText);
            if (!confirmed)
            {
                return;
            }

            using var db = new AppDbContext();
            var customer = db.Customers.FirstOrDefault(c => c.Id == _customerId);
            if (customer == null)
            {
                ShowError("Deze klant bestaat niet (meer).");
                return;
            }

            // Actief wordt inactief en andersom
            customer.IsActive = !customer.IsActive;
            db.SaveChanges();

            ShowButtons(customer);
            ShowSuccess(customer.IsActive ? "Actief gemaakt." : "Inactief gemaakt.");
        }

        // Contracten, facturen en bezoeken hebben nog geen eigen scherm: die komen in een volgend ticket.
        // Alle drie de knoppen gebruiken deze methode; de Tag zegt welke knop het is.
        private void linkedButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            Frame.Navigate(typeof(PlaceholderPage), $"{button.Tag} van {titleTextBlock.Text}");
        }

        // SG - De knop Offertes opent de offertelijst, gefilterd op deze klant (het klant-Id gaat mee)
        private void quotesButton_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(QuotesPage), _customerId);
        }

        // Toont een ContentDialog met 'Annuleren' en een bevestigknop. Geeft true terug als er bevestigd is.
        private async Task<bool> AskConfirmation(string title, string question, string confirmButtonText)
        {
            if (_dialogOpen)
            {
                return false;
            }

            var dialog = new ContentDialog
            {
                Title = title,
                Content = question,
                PrimaryButtonText = confirmButtonText,
                CloseButtonText = "Annuleren",
                DefaultButton = ContentDialogButton.Primary,
                XamlRoot = this.XamlRoot
            };

            _dialogOpen = true;
            var result = await dialog.ShowAsync();
            _dialogOpen = false;

            return result == ContentDialogResult.Primary;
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

        // "Ingeborg van Lier" wordt "I. van Lier"
        private static string ShortName(string name)
        {
            string[] parts = name.Split(' ', 2);
            if (parts.Length < 2)
            {
                return name;
            }
            return parts[0][0] + ". " + parts[1];
        }

        // "Grote Markt 3a" wordt straat "Grote Markt" en huisnummer "3a".
        // Het laatste woord is het huisnummer, maar alleen als het met een cijfer begint.
        private static int HouseNumberPosition(string text)
        {
            int lastSpace = text.LastIndexOf(' ');
            if (lastSpace > 0 && char.IsDigit(text[lastSpace + 1]))
            {
                return lastSpace;
            }
            return -1;
        }

        private static string Street(string text)
        {
            text = text.Trim();
            int position = HouseNumberPosition(text);
            return position == -1 ? text : text.Substring(0, position).Trim();
        }

        private static string HouseNumber(string text)
        {
            text = text.Trim();
            int position = HouseNumberPosition(text);
            return position == -1 ? "" : text.Substring(position + 1);
        }
    }
}