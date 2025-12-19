using CRM.Application.DTOs.Lead;
using CRM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Application.Interfaces.IRepositories
{
    public interface ILeadRepository
    {
        //Task<List<LeadListDto>> GetAllAsync();
        //Task<List<LeadListDto>> GetByUserAsync(int userId);
        Task<Lead> GetByIdAsync(int id);
        Task<List<Lead>> GetByCustomerIdAsync(int customerId);
        Task<int> AddAsync(Lead lead);
        Task<int> UpdateAsync(Lead lead);
        Task<int> DeleteAsync(int id);
        Task<List<Lead>> GetAllAsync();
        Task<List<Lead>> GetByUserAsync(int userId);
    }
}
