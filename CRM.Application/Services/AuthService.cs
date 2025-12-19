using CRM.Application.Interfaces.IRepositories;
using CRM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;


namespace CRM.Application.Services
{
    public class AuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IConfiguration _config;
        public AuthService(IUserRepository userRepository, IConfiguration config)
        {
            _userRepo = userRepository;
            _config = config;
        }
        public async Task<bool> RegisterAsync(User user, string password)
        {
            // check if email exists
            var existing = await _userRepo.GetByEmailAsync(user.Email);
            if (existing != null)
                throw new Exception("Email already registered");

            // hash password
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);

            // save user
            var result = await _userRepo.AddAsync(user);
            return result > 0;
        }
        public async Task<string> LoginAsync(string email, string password)
        {
            //var user = await _userRepo.GetByEmailAsync(email);
            //if (user == null)
            //    throw new Exception("User not found");

            //// validate password
            //bool ok = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
            //if (!ok)
            //    throw new Exception("Invalid password");

            //return user;

            var user = await _userRepo.GetByEmailAsync(email);
            if (user == null)
                throw new Exception("User not found");

            bool ok = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
            if (!ok)
                throw new Exception("Invalid password");

            return GenerateJwtToken(user);
        }
        private string GenerateJwtToken(User user)
        {
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);

            var creds = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256
            );

            //var claims = new List<Claim>
            //{
            //    new Claim("UserId", user.Id.ToString()),
            //    new Claim(ClaimTypes.Email, user.Email),
            //    new Claim("RoleId", user.RoleId.ToString())
            //};
            var claims = new List<Claim>
            {
                new Claim("UserId", user.Id.ToString()),
                new Claim("email", user.Email),
                new Claim("role", user.RoleId.ToString()),

               //new Claim("UserId", user.Id.ToString()),
               //new Claim(ClaimTypes.Email, user.Email),
               //new Claim(ClaimTypes.Role, user.RoleId.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    Convert.ToDouble(_config["Jwt:ExpireMinutes"])
                ),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}