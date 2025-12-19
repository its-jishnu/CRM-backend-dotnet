using CRM.Application.DTOs.Common;
using CRM.Application.DTOs.Lead;
using CRM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Infrastructure.Data
{
    public class CRMDbContext:DbContext
    {
        public CRMDbContext(DbContextOptions<CRMDbContext> options):base(options)
        {
            
        }
        public DbSet<Lead> Leads { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Activity> Activities { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<OrderHeader> OrderHeaders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Employee> Employees { get; set; }

        public DbSet<DashboardStatsDto> DashboardStats { get; set; }
        public DbSet<LeadListDto> LeadListDtos { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DashboardStatsDto>().HasNoKey().ToView(null);
            modelBuilder.Entity<LeadListDto>().HasNoKey().ToView(null);
        }

    }
}
