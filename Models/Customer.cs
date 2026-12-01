using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace E3_Barroc_Intens.Models
{
    public class Customer
    {
        public int Id { get; set; }

        // Leeg (null) zolang het een prospect is
        [MaxLength(20)]
        public string? CustomerNumber { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(150)]
        public string? Email { get; set; }

        public bool IsCustomer { get; set; }
        public bool IsActive { get; set; } = true;

        // Bezoekadres 
        [MaxLength(100)] public string? VisitStreet { get; set; }
        [MaxLength(10)] public string? VisitHouseNumber { get; set; }
        [MaxLength(10)] public string? VisitPostalCode { get; set; }
        [MaxLength(100)] public string? VisitCity { get; set; }

        // Factuuradres
        [MaxLength(100)] public string? InvoiceStreet { get; set; }
        [MaxLength(10)] public string? InvoiceHouseNumber { get; set; }
        [MaxLength(10)] public string? InvoicePostalCode { get; set; }
        [MaxLength(100)] public string? InvoiceCity { get; set; }

        // BKR-check
        public bool BkrChecked { get; set; }
        public DateTime? BkrCheckedAt { get; set; }
        public int? BkrCheckedById { get; set; }
        public User? BkrCheckedBy { get; set; }

        public List<Note> Notes { get; set; } = new();
        public List<Contract> Contracts { get; set; } = new();

        [NotMapped] public bool IsProspect => !IsCustomer;
        [NotMapped] public bool IsActiveCustomer => IsCustomer && IsActive;
        [NotMapped] public bool IsInactive => !IsActive;
        [NotMapped] public bool IsActiveProspect => !IsCustomer && IsActive;
    }
}
    