using CRM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Application.Interfaces.IRepositories
{
    public interface IActivityRepository
    {
        Task<Activity> GetByIdAsync(int id);
        Task<List<Activity>> GetByLeadIdAsync(int leadId);
        Task<int> AddAsync(Activity activity);
        Task<int> UpdateAsync(Activity activity);
        Task<int> DeleteAsync(int id);
    }
}
