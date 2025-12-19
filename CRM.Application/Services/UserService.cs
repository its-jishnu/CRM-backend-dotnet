using CRM.Application.Interfaces.IRepositories;
using CRM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Application.Services
{

    public class UserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<bool> AddAsync(User user, int roleId)
        {
            // Only Admin can add users
            if (roleId != 1)
                return false;

            var result = await _userRepository.AddAsync(user);
            return result > 0;
        }

        public async Task<bool> UpdateAsync(User user, int roleId)
        {
            // Only Admin can update users
            if (roleId != 1)
                return false;

            var result = await _userRepository.UpdateAsync(user);
            return result > 0;
        }

        public async Task<bool> DeleteAsync(int id, int roleId)
        {
            // Only Admin can delete users
            if (roleId != 1)
                return false;

            var result = await _userRepository.DeleteAsync(id);
            return result > 0;
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _userRepository.GetAllAsync();
        }

        public async Task<User> GetByIdAsync(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }
    }
}
