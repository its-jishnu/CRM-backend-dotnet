using CRM.Application.DTOs.Common;
using CRM.Application.Interfaces.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Application.Services
{
    public class DashboardService
    {
        private readonly IDashboardRepository _repository;
        public DashboardService(IDashboardRepository dashboardRepository)
        {
            _repository = dashboardRepository;

        }
        public async Task<DashboardStatsDto> GetStatsAsync()
        {
            return await _repository.GetDashboardStatsAsync();
        }
    }
}
