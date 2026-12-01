using System;
using System.Collections.Generic;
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


    }
}
