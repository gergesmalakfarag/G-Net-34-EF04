using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_EF04.Models
{
    internal class Account
    {
        [Key]
        public string AccountNumber { get; set; }
        public decimal CurrentBalance { get; set; }
        public string AccountType { get; set; }
        public DateTime OpeningDate { get; set; }

        // Relationships
        public int BranchId { get; set; }
        public Branch Branch { get; set; }

        public ICollection<Transaction> Transactions { get; set; } // 1:M
        public ICollection<AccountCustomer> AccountCustomers { get; set; } // M:M
    }
}
