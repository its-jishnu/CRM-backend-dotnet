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
    public class ContactRepository:IContactRepository
    {
        private readonly CRMDbContext _dbcon;
        public ContactRepository(CRMDbContext dbcon)
        {
            _dbcon = dbcon;
        }
        public async Task<Contact> GetByIdAsync(int id)
        {
            var result= await _dbcon.Contacts.FromSqlRaw("EXEC sp_GetContactById @p0", id)
                .ToListAsync();
            return result.FirstOrDefault();
        }
        public async Task<List<Contact>> GetByCustomerIdAsync(int customerId)
        {
            return await _dbcon.Contacts.FromSqlRaw("EXEC sp_GetContactsByCustomerId @p0", customerId).
                ToListAsync();
        }
        public async Task<int> AddAsync(Contact objcontact)
        {
            return await _dbcon.Database.ExecuteSqlRawAsync("sp_AddContact @p0, @p1, @p2, @p3",
                 objcontact.CustomerId,
                 objcontact.FullName,
                 objcontact.Email,
                 objcontact.Phone);
        }
        public async Task<int> UpdateAsync(Contact objcontact)
        {
            return await _dbcon.Database.ExecuteSqlRawAsync(
               "EXEC sp_UpdateContact @p0, @p1, @p2, @p3,@p4",
               objcontact.Id,
    objcontact.CustomerId,
    objcontact.FullName,
    objcontact.Email,
    objcontact.Phone
           );
        }
        public async Task<int> DeleteAsync(int id)
        {
            return await _dbcon.Database.ExecuteSqlRawAsync(
                "EXEC sp_DeleteContact @p0", id
            );
        }
        public async Task<(List<Contact>, int)> GetPagedAsync(PaginationFilter filter)
        {
            // 1. Get paged data
            var data = await _dbcon.Contacts.FromSqlRaw(
                "EXEC sp_GetContactsPaged @p0, @p1, @p2, @p3, @p4",
                filter.PageNumber,
                filter.PageSize,
                filter.Search,
                filter.SortBy,
                filter.SortOrder
            ).ToListAsync();

            // 2. Get total count
            //int totalCount = await _dbcon.Contacts
            //    .FromSqlRaw(
            //        "EXEC sp_GetContactsCount @p0",
            //        filter.Search
            //)
            //.CountAsync();
            var query = _dbcon.Contacts.AsQueryable();

            if (!string.IsNullOrEmpty(filter.Search))
            {
                query = query.Where(c => c.FullName.Contains(filter.Search));
            }

            //return (data, totalCount);
            int totalCount = await query.CountAsync();
            return (data, totalCount);
        }
    }
}
