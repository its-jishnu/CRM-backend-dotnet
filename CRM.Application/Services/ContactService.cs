using CRM.Application.DTOs.Common;
using CRM.Application.Interfaces.IRepositories;
using CRM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Application.Services
{
    public class ContactService
    {
        private readonly IContactRepository _conRepo;
        public ContactService(IContactRepository conrepo)
        {
            _conRepo = conrepo; 
        }
        public async Task<List<Contact>> GetByCustomerIdAsync(int customerId)
        {
            return await _conRepo.GetByCustomerIdAsync(customerId);
        }

        public async Task<Contact> GetByIdAsync(int id)
        {
            return await _conRepo.GetByIdAsync(id);
        }

        public async Task<bool> AddAsync(Contact contact)
        {
            var result = await _conRepo.AddAsync(contact);
            return result > 0;
        }

        public async Task<bool> UpdateAsync(Contact contact)
        {
            var result = await _conRepo.UpdateAsync(contact);
            return result > 0;
        }

        public async Task<bool> DeleteAsync(int id, int roleId)
        {
            // SAME PERMISSION RULE AS CUSTOMER
            if (roleId != 1)
                return false;

            var result = await _conRepo.DeleteAsync(id);
            return result > 0;
        }
        public async Task<PagedResponse<Contact>> GetPagedAsync(PaginationFilter filter)
        {
            var (data, total) = await _conRepo.GetPagedAsync(filter);

            return new PagedResponse<Contact>
            {
                Data = data,
                TotalCount = total,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize
            };
        }

    }
}
//public async Task<Contact> GetByIdAsync(int id)
//{
//    if (id <= 0)
//        throw new ArgumentException(" ID must be greater than zero.");

//    return await _conRepo.GetByIdAsync(id);
//}

//        public async Task<List<Contact>> GetByCustomerIdAsync(int CusId)
//        {
//            if(CusId<=0)
//                throw new ArgumentException("Customer ID must be greater than zero.", nameof(CusId));

//            return await _conRepo.GetByCustomerIdAsync(CusId);
//        }
//        public async Task<bool> AddAsync(Contact objcon)
//        {
//            if (objcon.CustomerId <= 0)
//                throw new Exception("CustomerId is required");

//            if (string.IsNullOrWhiteSpace(objcon.FullName))
//                throw new Exception("FullName is required");

//            var result = await _conRepo.AddAsync(objcon);
//            return result>0;
//        }
//        public async Task<bool> UpdateAsync(Contact objcon)
//        {
//            if (objcon.Id <= 0)
//                throw new Exception("Contact ID is required");
//            var result = await _conRepo.UpdateAsync(objcon);
//            return result>0;
//        }
//        public async Task<bool> DeleteAsync(int id)
//        {
//            if (id <= 0)
//                throw new Exception("Contact ID is required");
//            var result = await _conRepo.DeleteAsync(id);
//            return result > 0;
//        }
//    }
//}
