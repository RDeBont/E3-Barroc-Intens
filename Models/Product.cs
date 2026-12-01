using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
    }
}
