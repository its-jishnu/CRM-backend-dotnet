using CRM.Application.Interfaces.IRepositories;
using CRM.Domain.Entities;
using CRM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Infrastructure.Repositories
{
    public class LeadRepository:ILeadRepository
    {
        private readonly CRMDbContext _dbcon;
        public LeadRepository(CRMDbContext dbcon)
        {
            _dbcon = dbcon;
        }

        public async Task<Lead> GetByIdAsync(int id)
        {
            var result= await _dbcon.Leads
                .FromSqlRaw("EXEC sp_GetLeadById @p0", id)
                .ToListAsync();
            return result.FirstOrDefault();
        }

        public async Task<List<Lead>> GetByCustomerIdAsync(int customerId)
        {
            return await _dbcon.Leads
                .FromSqlRaw("EXEC sp_GetLeadsByCustomerId @p0", customerId)
                .ToListAsync();
        }

        public async Task<int> AddAsync(Lead lead)
        {
            return await _dbcon.Database.ExecuteSqlRawAsync(
                "EXEC sp_AddLead @p0, @p1, @p2, @p3",
                lead.CustomerId,
                lead.Title,
                lead.ExpectedRevenue,
                (int)lead.Status
            );
        }

        public async Task<int> UpdateAsync(Lead lead)
        {
            return await _dbcon.Database.ExecuteSqlRawAsync(
                "EXEC sp_UpdateLead @p0, @p1, @p2, @p3,@p4",
                lead.Id,
                lead.Title,
                lead.ExpectedRevenue,
                (int)lead.Status,
                lead.AssignedUserId
            );
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _dbcon.Database.ExecuteSqlRawAsync(
                "EXEC sp_DeleteLead @p0", id
            );
        }

        public async Task<List<Lead>> GetAllAsync()
        {
            var result= await _dbcon.Leads
                .FromSqlRaw("EXEC sp_GetAllLeads")
                .ToListAsync();
            return result;
        }

        public async Task<List<Lead>> GetByUserAsync(int userId)
        {
            return await _dbcon.Leads
                .FromSqlRaw("EXEC sp_GetLeadsByUser @p0", userId)
                .ToListAsync();
        }
    }
}
