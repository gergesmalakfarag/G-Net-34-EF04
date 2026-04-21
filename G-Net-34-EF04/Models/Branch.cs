using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_34_EF04.Models
{
    internal class Branch
    {
        [Key]
        public int Code { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }

        // Relationships
        public Manager Manager { get; set; } // 1:1
        public ICollection<Account> Accounts { get; set; } // 1:M
    }
}
