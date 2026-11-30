using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E3_Barroc_Intens.Models
{
    public class StockMutation
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public DateTime MutationDate { get; set; } = DateTime.Now;

        // Positief = bij, negatief = af
        public int Quantity { get; set; }

        [Required, MaxLength(255)]
        public string Reason { get; set; } = string.Empty;
    }
}
