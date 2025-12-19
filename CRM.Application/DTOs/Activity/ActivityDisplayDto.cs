using CRM.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Application.DTOs.Activity
{
    public class ActivityDisplayDto
    {
        public int Id { get; set; }

        public int LeadId { get; set; }      // Activity belongs to a Lead

        public ActivityType Type { get; set; }
        public string Description { get; set; }
        public DateTime ActivityDate { get; set; }

    }
}
