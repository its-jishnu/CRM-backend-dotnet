using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }              // Primary Key

        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; } // Store hashed password

        public int RoleId { get; set; }          // Foreign key
        public Role Role { get; set; }
    }
}
