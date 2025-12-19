using CRM.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Domain.Entities
{
    public class Lead
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }   // The customer who owns this lead
        public Customer Customer { get; set; }

        public string Title { get; set; }      // Example: "Website redesign"
        public decimal ExpectedRevenue { get; set; }

        public LeadStatus Status { get; set; } // Enum we will create
        public string? LostReason { get; set; }
        public int? AssignedUserId { get; set; }
        
        public DateTime CreatedAt { get; set; }

        //[NotMapped]
        //public string CustomerName { get; set; }

        //[NotMapped]
        //public string AssignedUserName { get; set; }
    }
}
