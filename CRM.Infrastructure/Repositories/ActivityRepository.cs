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
    public class ActivityRepository:IActivityRepository
    {
        private readonly CRMDbContext _dbcon;
        public ActivityRepository(CRMDbContext  dbcon)
        {
            _dbcon = dbcon;
        }
        public async Task<Activity> GetByIdAsync(int id)
        {
            return await _dbcon.Activities
                .FromSqlRaw("EXEC sp_GetActivityById @p0", id)
                .FirstOrDefaultAsync();
        }

        public async Task<List<Activity>> GetByLeadIdAsync(int leadId)
        {
            return await _dbcon.Activities
                .FromSqlRaw("EXEC sp_GetActivitiesByLeadId @p0", leadId)
                .ToListAsync();
        }

        public async Task<int> AddAsync(Activity activity)
        {
            return await _dbcon.Database.ExecuteSqlRawAsync(
                "EXEC sp_AddActivity @p0, @p1, @p2, @p3, @p4",
                activity.LeadId,
                (int)activity.Type,             // enum -> int
                activity.Description,
                activity.ActivityDate,
                activity.CreatedByUserId
            );
        }

        public async Task<int> UpdateAsync(Activity activity)
        {
            return await _dbcon.Database.ExecuteSqlRawAsync(
                "EXEC sp_UpdateActivity @p0, @p1, @p2, @p3",
                activity.Id,
                (int)activity.Type,
                activity.Description,
                activity.ActivityDate
            );
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _dbcon.Database.ExecuteSqlRawAsync(
                "EXEC sp_DeleteActivity @p0", id
            );
        }
    }
}
