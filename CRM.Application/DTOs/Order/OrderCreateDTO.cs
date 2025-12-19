using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Application.DTOs.Order
{
    public class OrderCreateDTO
    {
        public int CustomerId { get; set; }
        public List<OrderItemCreateDTO> Items { get; set; }
    }
}
