using CRM.Application.DTOs.Common;
using CRM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Application.Interfaces.IRepositories
{
    public interface IContactRepository
    {
        Task<Contact> GetByIdAsync(int id);
        Task<List<Contact>> GetByCustomerIdAsync(int customerId);
        Task<int> AddAsync(Contact contact);
        Task<int> UpdateAsync(Contact contact);
        Task<int> DeleteAsync(int id);
        Task<(List<Contact>, int)> GetPagedAsync(PaginationFilter filter);

    }
}
