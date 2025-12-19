using CRM.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Domain.Entities
{
    public class Activity
    {
        public int Id { get; set; }

        public int LeadId { get; set; }      // Activity belongs to a Lead
        public Lead Lead { get; set; }

        public ActivityType Type { get; set; }
        public string Description { get; set; }
        public DateTime ActivityDate { get; set; }

        public int CreatedByUserId { get; set; }  // The sales person who added the activity
    }
}
