using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E3_Barroc_Intens.Models.Enums;

namespace E3_Barroc_Intens.Models
{
    public class Contract
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public DateTime QuoteDate { get; set; } = DateTime.Now;

        public QuoteStatus Status { get; set; } = QuoteStatus.Draft;

        public List<ContractLine> Lines { get; set; } = new();

        // SG - Offertenummer: Id 23 wordt "O-0023"
        [NotMapped] public string QuoteNumber => "O-" + Id.ToString("0000");

        // Naam van de klant voor in het offerteoverzicht (Customer moet dan zijn meegeladen)
        [NotMapped] public string CustomerName => Customer?.Name ?? string.Empty;

        // SG - Totaal per maand: van alle regels het aantal keer de afgesproken prijs, bij elkaar opgeteld
        [NotMapped] public decimal MonthlyTotal => Lines.Sum(l => l.Quantity * l.AgreedPrice);

        // SG - Eenmalige kosten: de installatiekosten van de producten (koffiebonen hebben die niet, dan telt 0)
        [NotMapped] public decimal OneTimeTotal => Lines.Sum(l => l.Quantity * (l.Product.InstallationCost ?? 0));

        // SG - De bedragen als tekst in Nederlandse notatie, bijv. "€ 1.681,20"
        [NotMapped] public string MonthlyTotalText => MonthlyTotal.ToString("C", new CultureInfo("nl-NL"));
        [NotMapped] public string OneTimeTotalText => OneTimeTotal.ToString("C", new CultureInfo("nl-NL"));

        // SG - Statuslabel in de lijst: precies één hiervan is true
        [NotMapped] public bool IsDraft => Status == QuoteStatus.Draft;
        [NotMapped] public bool IsSent => Status == QuoteStatus.Sent;
        [NotMapped] public bool IsAccepted => Status == QuoteStatus.Accepted;
        [NotMapped] public bool IsRejected => Status == QuoteStatus.Rejected;
    }
}
