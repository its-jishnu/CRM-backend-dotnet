using CRM.Application.DTOs.Common;
using CRM.Application.Interfaces.IRepositories;
using CRM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Infrastructure.Repositories
{
    public class DashboardRepository:IDashboardRepository
    {
        private readonly CRMDbContext _dbcon;
        public DashboardRepository(CRMDbContext dbcon)
        {
            _dbcon = dbcon;
        }
        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            var result= await _dbcon.DashboardStats
                .FromSqlRaw("EXEC sp_GetDashboardStats")
                .ToListAsync();
            return result.FirstOrDefault();
        }
    }
}
