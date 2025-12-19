using AutoMapper;
using CRM.Application.DTOs.Common;
using CRM.Application.DTOs.User;
using CRM.Application.Services;
using CRM.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Nine_CRM_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : Controller
    {
       private readonly UserService _userService;
        private readonly IMapper _mapper;
        public UserController(UserService userService,IMapper mapper)
        {
            _userService = userService;
            _mapper = mapper;
        }

        [Authorize(Roles = "1")]    // Only Admin
        [HttpPost]
        public async Task<IActionResult> Add(CreateUserDTO dto)
        {
            int roleId = int.Parse(User.FindFirst(ClaimTypes.Role).Value);

            var user = _mapper.Map<User>(dto);
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var result = await _userService.AddAsync(user, roleId);

            //return result ? Ok("User created") : BadRequest("Not allowed");
            if (!result)
                return BadRequest(ApiResponse<bool>.Fail("Not allowed or failed to create user"));

            return Ok(ApiResponse<bool>.SuccessResult(true, "User created successfully"));
        }

        [Authorize(Roles = "1")]
        [HttpPut]
        public async Task<IActionResult> Update(UpdateUserDTO dto)
        {
            int roleId = int.Parse(User.FindFirst(ClaimTypes.Role).Value);

            var user = _mapper.Map<User>(dto);

            var result = await _userService.UpdateAsync(user, roleId);

            //return result ? Ok("User updated") : BadRequest("Not allowed");
            if (!result)
                return BadRequest(ApiResponse<bool>.Fail("Not allowed or failed to update user"));

            return Ok(ApiResponse<bool>.SuccessResult(true, "User updated successfully"));
        }

        [Authorize(Roles = "1")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            int roleId = int.Parse(User.FindFirst(ClaimTypes.Role).Value);

            var result = await _userService.DeleteAsync(id, roleId);

            //return result ? Ok("User deleted") : BadRequest("Not allowed");
            if (!result)
                return BadRequest(ApiResponse<bool>.Fail("Not allowed or failed to delete user"));

            return Ok(ApiResponse<bool>.SuccessResult(true, "User deleted successfully"));
        }
        [Authorize(Roles = "1")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetAllAsync();
            var dto = _mapper.Map<List<DisplayUSERDTO>>(users);
            //return Ok(_mapper.Map<List<DisplayUSERDTO>>(users));
            return Ok(ApiResponse<IEnumerable<DisplayUSERDTO>>.SuccessResult(dto));
        }
          [Authorize(Roles = "1")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            //return Ok(_mapper.Map<DisplayUSERDTO>(user));
            if (user == null)
                return NotFound(ApiResponse<string>.Fail("User not found"));
            var dto = _mapper.Map<EditUserDTO>(user);

            return Ok(ApiResponse<EditUserDTO>.SuccessResult(dto));
        }
    }
}
