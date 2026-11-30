using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace E3_Barroc_Intens.Models
{
    public class ContractLine
    {

        public int Id { get; set; }

        public int ContractId { get; set; }
        public Contract Contract { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int Quantity { get; set; }

        [Precision(10, 2)]
        public decimal AgreedPrice { get; set; }
    }
}
