using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Domain.Enums
{
    public enum LeadStatus
    {
        New = 0,
        Contacted = 1,
        Qualified = 2,
        Proposal = 3,
        Won = 4,
        Lost = 5
    }
}
