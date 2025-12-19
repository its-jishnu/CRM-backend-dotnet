using CRM.Application.DTOs.Common;
using CRM.Application.Interfaces.IRepositories;
using CRM.Domain.Entities;
using CRM.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Application.Services
{
    public class CustomerService
    {
        private readonly ICustomerRepository _custoRepo;
        public CustomerService(ICustomerRepository cusrepo)
        {
            _custoRepo = cusrepo;
        }

        public Task<List<Customer>> GetAllAsync()
        => _custoRepo.GetAllAsync();

        public Task<bool> AddAsync(Customer customer)
            => _custoRepo.AddAsync(customer).ContinueWith(t => t.Result > 0);

        public Task<bool> UpdateAsync(Customer customer)
            => _custoRepo.UpdateAsync(customer).ContinueWith(t => t.Result > 0);

        public async Task<bool> DeleteAsync(int id, int roleId)
        {
            if (roleId == (int)RoleType.SalesUser)
                throw new Exception("Sales users cannot delete customers");

            return await _custoRepo.DeleteAsync(id) > 0;
        }
        public async Task<PagedResponse<Customer>> GetPagedAsync(PaginationFilter filter)
        {
            var (data, total) = await _custoRepo.GetPagedAsync(filter);

            return new PagedResponse<Customer>
            {
                Data = data,
                TotalCount = total,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize
            };
        }

        public async Task<Customer> GetByIdAsync(int id)
        {
            return await _custoRepo.GetByIdAsync(id);
        }
    }
}
