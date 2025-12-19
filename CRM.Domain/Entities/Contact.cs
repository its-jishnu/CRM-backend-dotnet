using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Domain.Entities
{
    public class Contact
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }  // Foreign key reference

        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        // Navigation
        public Customer Customer { get; set; }
    }
}
