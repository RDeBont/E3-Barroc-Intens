using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E3_Barroc_Intens.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace E3_Barroc_Intens.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required, MaxLength(20)]
        public string ProductCode { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Brand { get; set; }

        public string? Description { get; set; }

        public ProductCategory Category { get; set; }

        [Required, MaxLength(30)]
        public string Unit { get; set; } = string.Empty; 

        [Precision(10, 2)]
        public decimal PriceExclVat { get; set; }

        [Precision(5, 2)]
        public decimal VatPercentage { get; set; } = 21m;

        [Precision(10, 2)]
        public decimal? InstallationCost { get; set; }

        public int Stock { get; set; }

        public bool IsActive { get; set; } = true;

        // Onder dit aantal stuks is de voorraad laag
        public const int LowStockThreshold = 3;

        // Statuslabel in de productenlijst: één per product, inactief gaat voor de voorraad
        [NotMapped] public bool IsInactive => !IsActive;
        [NotMapped] public bool IsAvailable => IsActive && Stock >= LowStockThreshold;
        [NotMapped] public bool IsLowStock => IsActive && Stock > 0 && Stock < LowStockThreshold;
        [NotMapped] public bool IsOutOfStock => IsActive && Stock <= 0;

        [NotMapped]
        public string CategoryName => Category switch
        {
            ProductCategory.CoffeeMachines => "Koffiemachine",
            ProductCategory.CoffeeBeans => "Koffiebonen",
            ProductCategory.MaintenanceParts => "Onderdeel",
            _ => throw new ArgumentOutOfRangeException(nameof(Category), Category, "Onbekende productgroep")
        };

        // Eenheid in het Nederlands voor op het scherm (in de database staat het in het Engels)
        [NotMapped]
        public string UnitName => Unit switch
        {
            "per month" => "per maand",
            "per piece" => "per stuk",
            _ => Unit
        };
    }
}
