using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Application.DTOs.Lead
{
    public class LeadListDto
    {

        public int Id { get; set; }
        public string Title { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string Status { get; set; }
        public int? AssignedUserId { get; set; }
        public string AssignedUserName { get; set; }
    }

    
}
