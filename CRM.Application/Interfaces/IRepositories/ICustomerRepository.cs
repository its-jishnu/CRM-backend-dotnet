using CRM.Application.DTOs.Common;
using CRM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Application.Interfaces.IRepositories
{
    public interface ICustomerRepository
    {
        Task<Customer> GetByIdAsync(int id);
        Task<List<Customer>> GetAllAsync();
        Task <int> AddAsync(Customer customer);
        Task <int> UpdateAsync(Customer customer);
        Task <int>DeleteAsync(int id);
        Task<(List<Customer>, int)> GetPagedAsync(PaginationFilter filter);

    }

}
