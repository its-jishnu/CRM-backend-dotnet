using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Application.DTOs.User
{
    public class DisplayUSERDTO
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public int RoleId { get; set; }
    }
}
