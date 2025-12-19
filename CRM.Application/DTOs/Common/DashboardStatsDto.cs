using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Application.DTOs.Common
{
   
    public class DashboardStatsDto
    {

        public int TotalCustomers { get; set; }
        public int TotalOrders { get; set; }
        public int TotalLeads { get; set; }
        public int TotalUsers { get; set; }

        public int OrdersToday { get; set; }
        public decimal RevenueToday { get; set; }
    }
}
