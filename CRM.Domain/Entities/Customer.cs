using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Domain.Entities
{
    public class Customer
    {
        public int Id { get; set; }          // unique key
        public string Name { get; set; }
        public string CompanyName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        // Navigation properties
        public List<Contact> Contacts { get; set; }
        public List<Lead> Leads { get; set; }
    }
}
