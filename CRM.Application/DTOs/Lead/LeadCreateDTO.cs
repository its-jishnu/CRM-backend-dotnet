using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Application.DTOs.Lead
{
    public class LeadCreateDTO
    {
        public string Title { get; set; }
        public int CustomerId { get; set; }
        public int AssignedUserId { get; set; }
    }
}
