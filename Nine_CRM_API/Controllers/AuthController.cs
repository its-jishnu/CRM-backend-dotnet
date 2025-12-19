using AutoMapper;
using CRM.Application.DTOs.Common;
using CRM.Application.DTOs.User;
using CRM.Application.Interfaces.IRepositories;
using CRM.Application.Services;
using CRM.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Nine_CRM_API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : Controller
    {
        private readonly AuthService _authServ;
        private readonly IMapper _mapper;
        public AuthController(AuthService authService,IMapper mapper)
        {
            _authServ = authService;
            _mapper = mapper;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register(CreateUserDTO userdto)
        {
            var user = _mapper.Map<User>(userdto);
            var result = await _authServ.RegisterAsync(user, userdto.Password);
            //return result ? Ok("Registration successful") : BadRequest("Registration failed");
            if (!result)
                return BadRequest(ApiResponse<bool>.Fail("Registration failed"));

            return Ok(ApiResponse<bool>.SuccessResult(true, "Registration successful"));
        }
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(string email, string password)
        {

            Console.WriteLine($"EMAIL: {email}");
            Console.WriteLine($"PASSWORD: {password}");
            //var user = await _authServ.LoginAsync(email, password);
            //return Ok(user);
            var token = await _authServ.LoginAsync(email, password);
            //return Ok(new { token });
            if (token == null)
                return Unauthorized(ApiResponse<string>.Fail("Invalid email or password"));

            return Ok(ApiResponse<string>.SuccessResult(token, "Login successful"));
        }
    }
}
