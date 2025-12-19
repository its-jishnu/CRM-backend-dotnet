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
    public class UserRepository:IUserRepository
    {
        private readonly CRMDbContext _dbcon;
        public UserRepository(CRMDbContext dbcon)
        {
            _dbcon = dbcon;
        }
        public async Task<User> GetByIdAsync(int id)
        {
            var result= await _dbcon.Users
                .FromSqlRaw("EXEC sp_GetUserById @p0", id)
                .ToListAsync();
            return result.FirstOrDefault();
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            var data= await _dbcon.Users
                .FromSqlRaw("EXEC sp_GetUserByEmail @p0", email)
                .ToListAsync();
            return data.FirstOrDefault();
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _dbcon.Users
                .FromSqlRaw("EXEC sp_GetAllUsers")
                .ToListAsync();
        }

        public async Task<int> AddAsync(User user)
        {
            return await _dbcon.Database.ExecuteSqlRawAsync(
                "EXEC sp_AddNewUser @p0, @p1, @p2, @p3",
                user.FullName,
                user.Email,
                user.PasswordHash,
                user.RoleId
            );
        }

        public async Task<int> UpdateAsync(User user)
        {
            return await _dbcon.Database.ExecuteSqlRawAsync(
                "EXEC sp_UpdateUser @p0, @p1, @p2, @p3",
                user.Id,
                user.FullName,
                user.Email,
                user.RoleId
            );
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _dbcon.Database.ExecuteSqlRawAsync(
                "EXEC sp_DeleteUser @p0", id
            );
        }
    }
}
