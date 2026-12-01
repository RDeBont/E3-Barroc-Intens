using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using E3_Barroc_Intens.Data;
using E3_Barroc_Intens.Helpers;
using E3_Barroc_Intens.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;

namespace E3_Barroc_Intens.Views
{
    public sealed partial class KlantDetailPage : Page
    {
        private int _klantId;
        private bool _dialoogOpen;

        public KlantDetailPage()
        {
            InitializeComponent();
        }

        // SG - Vanuit het overzicht komt het Id van de aangeklikte klant mee. Bij 'Nieuwe intake' komt er niets mee.
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter == null)
            {
                StartNieuweIntake();
            }
            else
            {
                _klantId = (int)e.Parameter;
                LaadKlant();
            }
        }

        private void StartNieuweIntake()
        {
            _klantId = 0;
            titelTextBlock.Text = "Nieuwe intake";
            klantnummerTextBox.Text = "—";

            // SG - Notities, BKR en koppelingen kunnen pas als de prospect is opgeslagen
            bkrVastleggenButton.IsEnabled = false;
            rechterKolomScrollViewer.IsEnabled = false;
        }

        private void LaadKlant()
        {
            using var db = new AppDbContext();
            var klant = db.Klanten
                .Include(k => k.BkrMedewerker)
                .FirstOrDefault(k => k.Id == _klantId);

            if (klant == null)
            {
                ToonFout("Deze klant bestaat niet (meer).");
                return;
            }

            titelTextBlock.Text = klant.Naam;
            naamTextBox.Text = klant.Naam;
            klantnummerTextBox.Text = klant.Klantnummer ?? "—";
            telefoonTextBox.Text = klant.Telefoon ?? "";
            emailTextBox.Text = klant.Email ?? "";

            // SG - Straat en huisnummer staan in de database apart, op het scherm in één veld
            bezoekStraatTextBox.Text = $"{klant.BezoekStraat} {klant.BezoekHuisnummer}".Trim();
            bezoekPostcodeTextBox.Text = klant.BezoekPostcode ?? "";
            bezoekPlaatsTextBox.Text = klant.BezoekPlaats ?? "";

            factuurStraatTextBox.Text = $"{klant.FactuurStraat} {klant.FactuurHuisnummer}".Trim();
            factuurPostcodeTextBox.Text = klant.FactuurPostcode ?? "";
            factuurPlaatsTextBox.Text = klant.FactuurPlaats ?? "";

            // SG - Het vinkje staat niet in de database: het staat aan als beide adressen gelijk zijn
            bool adressenGelijk = bezoekStraatTextBox.Text == factuurStraatTextBox.Text
                && bezoekPostcodeTextBox.Text == factuurPostcodeTextBox.Text
                && bezoekPlaatsTextBox.Text == factuurPlaatsTextBox.Text;
            zelfdeAlsBezoekadresCheckBox.IsChecked = adressenGelijk;
            factuurAdresGrid.Visibility = adressenGelijk ? Visibility.Collapsed : Visibility.Visible;

            ToonBkr(klant.BkrUitgevoerd, klant.BkrDatum, klant.BkrMedewerker?.Naam);
            ToonKnoppen(klant);

            int aantalOffertes = db.Offertes.Count(o => o.KlantId == _klantId);
            offertesButton.Content = $"Offertes ({aantalOffertes})";

            LaadNotities();
        }

        private void LaadNotities()
        {
            using var db = new AppDbContext();
            var notities = db.Notities
                .Include(n => n.Medewerker)
                .Where(n => n.KlantId == _klantId)
                .OrderByDescending(n => n.Datum)
                .ToList();

            notitiesListView.ItemsSource = notities;
            geenNotitiesTextBlock.Visibility = notities.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        // SG - Groen blok met datum en medewerker, of geel blok met de knop 'Vastleggen'
        private void ToonBkr(bool uitgevoerd, DateTime? datum, string? medewerker)
        {
            if (uitgevoerd)
            {
                bkrUitgevoerdRun.Text = $"uitgevoerd op {datum:dd-MM-yyyy} door {KorteNaam(medewerker ?? "")}";
                bkrUitgevoerdBorder.Visibility = Visibility.Visible;
                bkrNietUitgevoerdBorder.Visibility = Visibility.Collapsed;
            }
            else
            {
                bkrUitgevoerdBorder.Visibility = Visibility.Collapsed;
                bkrNietUitgevoerdBorder.Visibility = Visibility.Visible;
            }
        }

        // Sg - De knoppen onderaan hangen af van de klant: alleen een prospect kan klant worden
        private void ToonKnoppen(Klant klant)
        {
            actiefButton.Content = klant.Actief ? "Inactief maken" : "Actief maken";
            actiefButton.Visibility = Visibility.Visible;
            omzettenButton.Visibility = klant.IsKlant ? Visibility.Collapsed : Visibility.Visible;
        }

        private void zelfdeAlsBezoekadresCheckBox_Click(object sender, RoutedEventArgs e)
        {
            if (zelfdeAlsBezoekadresCheckBox.IsChecked == true)
            {
                factuurAdresGrid.Visibility = Visibility.Collapsed;
            }
            else
            {
                factuurAdresGrid.Visibility = Visibility.Visible;
            }
        }

        private void opslaanButton_Click(object sender, RoutedEventArgs e)
        {
            // SG - Bij het vinkje is het factuuradres hetzelfde als het bezoekadres
            if (zelfdeAlsBezoekadresCheckBox.IsChecked == true)
            {
                factuurStraatTextBox.Text = bezoekStraatTextBox.Text;
                factuurPostcodeTextBox.Text = bezoekPostcodeTextBox.Text;
                factuurPlaatsTextBox.Text = bezoekPlaatsTextBox.Text;
            }

            // SG - Validatie met if-statements
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(naamTextBox.Text))
            {
                errors.Add("Vul een naam in.");
            }

            if (emailTextBox.Text != "" && (!emailTextBox.Text.Contains("@") || !emailTextBox.Text.Contains(".")))
            {
                errors.Add("Het e-mailadres is ongeldig.");
            }

            if (Huisnummer(bezoekStraatTextBox.Text).Length > 10 || Huisnummer(factuurStraatTextBox.Text).Length > 10)
            {
                errors.Add("Een huisnummer mag maximaal 10 tekens zijn.");
            }

            if (errors.Count > 0)
            {
                ToonFout(string.Join(" ", errors));
                return;
            }

            using var db = new AppDbContext();
            Klant? klant;

            if (_klantId == 0)
            {
                // SG - Nieuwe intake: een nieuwe prospect aanmaken
                klant = new Klant { IsKlant = false, Actief = true };
                db.Klanten.Add(klant);
            }
            else
            {
                klant = db.Klanten.FirstOrDefault(k => k.Id == _klantId);
                if (klant == null)
                {
                    ToonFout("Deze klant bestaat niet (meer).");
                    return;
                }
            }

            klant.Naam = naamTextBox.Text.Trim();
            klant.Telefoon = telefoonTextBox.Text.Trim();
            klant.Email = emailTextBox.Text.Trim();

            klant.BezoekStraat = Straat(bezoekStraatTextBox.Text);
            klant.BezoekHuisnummer = Huisnummer(bezoekStraatTextBox.Text);
            klant.BezoekPostcode = bezoekPostcodeTextBox.Text.Trim();
            klant.BezoekPlaats = bezoekPlaatsTextBox.Text.Trim();

            klant.FactuurStraat = Straat(factuurStraatTextBox.Text);
            klant.FactuurHuisnummer = Huisnummer(factuurStraatTextBox.Text);
            klant.FactuurPostcode = factuurPostcodeTextBox.Text.Trim();
            klant.FactuurPlaats = factuurPlaatsTextBox.Text.Trim();

            db.SaveChanges();

            // SG - Na het eerste opslaan van een nieuwe intake heeft de prospect een Id, dan kan de rest ook
            if (_klantId == 0)
            {
                _klantId = klant.Id;
                bkrVastleggenButton.IsEnabled = true;
                rechterKolomScrollViewer.IsEnabled = true;
                ToonKnoppen(klant);
            }

            titelTextBlock.Text = klant.Naam;
            ToonSucces("Opgeslagen.");
        }

        private void notitieToevoegenButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(notitieTextBox.Text))
            {
                ToonFout("Typ eerst een notitie.");
                return;
            }

            if (Session.CurrentUser == null)
            {
                ToonFout("Er is geen medewerker ingelogd.");
                return;
            }

            using var db = new AppDbContext();
            var notitie = new Notitie
            {
                KlantId = _klantId,
                MedewerkerId = Session.CurrentUser.Id,
                Datum = DateTime.Now,
                Tekst = notitieTextBox.Text.Trim()
            };
            db.Notities.Add(notitie);
            db.SaveChanges();

            notitieTextBox.Text = "";
            LaadNotities();
            ToonSucces("Notitie toegevoegd.");
        }

        private async void bkrVastleggenButton_Click(object sender, RoutedEventArgs e)
        {
            bool bevestigd = await VraagBevestiging("BKR-controle vastleggen",
                $"Wil je vastleggen dat de BKR-controle voor {titelTextBlock.Text} vandaag door jou is uitgevoerd?",
                "Vastleggen");
            if (!bevestigd)
            {
                return;
            }

            if (Session.CurrentUser == null)
            {
                ToonFout("Er is geen medewerker ingelogd.");
                return;
            }

            using var db = new AppDbContext();
            var klant = db.Klanten.FirstOrDefault(k => k.Id == _klantId);
            if (klant == null)
            {
                ToonFout("Deze klant bestaat niet (meer).");
                return;
            }

            klant.BkrUitgevoerd = true;
            klant.BkrDatum = DateTime.Today;
            klant.BkrMedewerkerId = Session.CurrentUser.Id;
            db.SaveChanges();

            ToonBkr(true, klant.BkrDatum, Session.CurrentUser.Naam);
            ToonSucces("BKR-controle vastgelegd.");
        }

        private async void omzettenButton_Click(object sender, RoutedEventArgs e)
        {
            bool bevestigd = await VraagBevestiging("Omzetten naar klant",
                $"Wil je {titelTextBlock.Text} omzetten naar klant? Er wordt dan een klantnummer toegekend.",
                "Omzetten");
            if (!bevestigd)
            {
                return;
            }

            using var db = new AppDbContext();
            var klant = db.Klanten.FirstOrDefault(k => k.Id == _klantId);
            if (klant == null)
            {
                ToonFout("Deze klant bestaat niet (meer).");
                return;
            }

            // SG - Businessregel: een prospect wordt pas klant als de BKR-controle is uitgevoerd
            if (!klant.BkrUitgevoerd)
            {
                ToonFout("Voer eerst de BKR-controle uit.");
                return;
            }

            // SG - Het nieuwe klantnummer is het hoogste bestaande klantnummer + 1
            var klantnummers = db.Klanten
                .Where(k => k.Klantnummer != null)
                .Select(k => k.Klantnummer)
                .ToList();

            int hoogsteNummer = 0;
            foreach (var klantnummer in klantnummers)
            {
                if (int.TryParse(klantnummer, out int nummer) && nummer > hoogsteNummer)
                {
                    hoogsteNummer = nummer;
                }
            }

            klant.IsKlant = true;
            klant.Klantnummer = (hoogsteNummer + 1).ToString();
            db.SaveChanges();

            klantnummerTextBox.Text = klant.Klantnummer;
            ToonKnoppen(klant);
            ToonSucces("Omgezet naar klant.");
        }

        private async void actiefButton_Click(object sender, RoutedEventArgs e)
        {
            string knopTekst = (string)actiefButton.Content;
            bool bevestigd = await VraagBevestiging(knopTekst, $"Wil je {titelTextBlock.Text} {knopTekst.ToLower()}?", knopTekst);
            if (!bevestigd)
            {
                return;
            }

            using var db = new AppDbContext();
            var klant = db.Klanten.FirstOrDefault(k => k.Id == _klantId);
            if (klant == null)
            {
                ToonFout("Deze klant bestaat niet (meer).");
                return;
            }

            // SG - Actief wordt inactief en andersom
            klant.Actief = !klant.Actief;
            db.SaveChanges();

            ToonKnoppen(klant);
            ToonSucces(klant.Actief ? "Actief gemaakt." : "Inactief gemaakt.");
        }

        // SG - !!! Offertes, contracten, facturen en bezoeken hebben nog geen eigen scherm: die komen in een volgend ticket.
        // SG - Alle vier de knoppen gebruiken deze methode; de Tag zegt welke knop het is.
        private void gekoppeldButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            Frame.Navigate(typeof(PlaceholderPage), $"{button.Tag} van {titelTextBlock.Text}");
        }

        // SG - Toont een ContentDialog met 'Annuleren' en een bevestigknop. Geeft true terug als er bevestigd is.
        private async Task<bool> VraagBevestiging(string titel, string vraag, string bevestigKnopTekst)
        {
            if (_dialoogOpen)
            {
                return false;
            }

            var dialog = new ContentDialog
            {
                Title = titel,
                Content = vraag,
                PrimaryButtonText = bevestigKnopTekst,
                CloseButtonText = "Annuleren",
                DefaultButton = ContentDialogButton.Primary,
                XamlRoot = this.XamlRoot
            };

            _dialoogOpen = true;
            var resultaat = await dialog.ShowAsync();
            _dialoogOpen = false;

            return resultaat == ContentDialogResult.Primary;
        }

        private void ToonFout(string bericht)
        {
            meldingTextBlock.Foreground = (Brush)Application.Current.Resources["BarrocFoutTekstBrush"];
            meldingTextBlock.Text = bericht;
        }

        private void ToonSucces(string bericht)
        {
            meldingTextBlock.Foreground = (Brush)Application.Current.Resources["BarrocSuccesTekstBrush"];
            meldingTextBlock.Text = bericht;
        }

        // SG - "Ingeborg van Lier" wordt "I. van Lier"
        private static string KorteNaam(string naam)
        {
            string[] delen = naam.Split(' ', 2);
            if (delen.Length < 2)
            {
                return naam;
            }
            return delen[0][0] + ". " + delen[1];
        }

        // SG - "Grote Markt 3a" wordt straat "Grote Markt" en huisnummer "3a".
        // SG - Het laatste woord is het huisnummer, maar alleen als het met een cijfer begint.
        private static int PositieVanHuisnummer(string tekst)
        {
            int laatsteSpatie = tekst.LastIndexOf(' ');
            if (laatsteSpatie > 0 && char.IsDigit(tekst[laatsteSpatie + 1]))
            {
                return laatsteSpatie;
            }
            return -1;
        }

        private static string Straat(string tekst)
        {
            tekst = tekst.Trim();
            int positie = PositieVanHuisnummer(tekst);
            return positie == -1 ? tekst : tekst.Substring(0, positie).Trim();
        }

        private static string Huisnummer(string tekst)
        {
            tekst = tekst.Trim();
            int positie = PositieVanHuisnummer(tekst);
            return positie == -1 ? "" : tekst.Substring(positie + 1);
        }
    }
}
