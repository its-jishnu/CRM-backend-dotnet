using CRM.Application.DTOs.Common;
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
    public class CustomerRepository : ICustomerRepository
    {

        private readonly CRMDbContext _dbcon;
        public CustomerRepository(CRMDbContext dbcon)
        {
            _dbcon = dbcon;
        }
        public async Task<Customer> GetByIdAsync(int id)
        {
            var result= await _dbcon.Customers.FromSqlRaw("EXEC sp_GetCustomerById @p0", id).
                ToListAsync();
            return result.FirstOrDefault();
        }
        public async Task<List<Customer>> GetAllAsync()
        {
            return await _dbcon.Customers.FromSqlRaw("EXEC sp_GetAllCustomers").ToListAsync();
        }
        public async Task<int> AddAsync(Customer objcu)
        {
           return  await _dbcon.Database.ExecuteSqlRawAsync(
                "EXEC sp_AddCustomer @p0, @p1, @p2, @p3",
                objcu.Name,
                objcu.CompanyName,
                objcu.Email,
                objcu.Phone
                );
        } 
        public async Task<int> UpdateAsync(Customer objcu)
        {
            return await _dbcon.Database.ExecuteSqlRawAsync(
                "EXEC sp_UpdateCustomer @p0, @p1, @p2, @p3, @p4",
                objcu.Id,
                objcu.Name,
                objcu.CompanyName,
                objcu.Email,
                objcu.Phone
                );
        }
        public async Task<int> DeleteAsync(int id)
        {
          return  await _dbcon.Database.ExecuteSqlRawAsync(
                "EXEC sp_DeleteCustomer @p0",
                id
                );
        }
        public async Task<(List<Customer>, int)> GetPagedAsync(PaginationFilter f)
        {
            var result = await _dbcon.Customers
                .FromSqlRaw("EXEC sp_GetCustomersPaged @p0, @p1, @p2, @p3, @p4",
                    f.PageNumber,
                    f.PageSize,
                    f.Search,
                    f.SortBy,
                    f.SortOrder)
                .ToListAsync();

            var total = await _dbcon.Customers
                .FromSqlRaw("EXEC sp_GetCustomersPaged @p0, @p1, @p2, @p3, @p4",
                    f.PageNumber,
                    f.PageSize,
                    f.Search,
                    f.SortBy,
                    f.SortOrder)
                .CountAsync();

            return (result, total);
        }

    }
}
