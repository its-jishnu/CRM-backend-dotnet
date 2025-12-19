using AutoMapper;
using CRM.Application.DTOs.Common;
using CRM.Application.DTOs.Customer;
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
    public class CustomerController : Controller
    {
        private readonly IMapper _mapper;
        private readonly CustomerService _cusSer;
        public CustomerController(CustomerService customerService, IMapper mapper)
        {
            _cusSer = customerService;  
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _cusSer.GetAllAsync();
            var dto = _mapper.Map<List<CustomerDisplayDTO>>(customers);
           return Ok(ApiResponse<IEnumerable<CustomerDisplayDTO>>
        .SuccessResult(dto));
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var customer = await _cusSer.GetByIdAsync(id);
            if (customer == null)
                return NotFound(ApiResponse<string>.Fail("Customer not found"));
            var dto = _mapper.Map<CustomerDisplayDTO>(customer);
            return Ok(ApiResponse<CustomerDisplayDTO>.SuccessResult(dto));

        }


        [HttpPost]
        public async Task<IActionResult> Add(CustomerCreateDTO dto)
        {
            var entity = _mapper.Map<Customer>(dto);

            var result = await _cusSer.AddAsync(entity);
            return Ok(ApiResponse<bool>.SuccessResult(true, "Customer created successfully"));
        }

  
        [HttpPut]
        public async Task<IActionResult> Update(CustomerUpdateDTO dto)
        {
            var entity = _mapper.Map<Customer>(dto);

            var result = await _cusSer.UpdateAsync(entity);
            //return result ? Ok("Customer updated") : BadRequest();
            return Ok(ApiResponse<bool>.SuccessResult(true, "Customer updated successfully"));
        }

 
        [HttpDelete("{id}")]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> Delete(int id)
        {
            int roleId = int.Parse(User.FindFirst(ClaimTypes.Role).Value);

            var result = await _cusSer.DeleteAsync(id, roleId);
            //return result ? Ok("Customer deleted") : BadRequest();
            return Ok(ApiResponse<bool>.SuccessResult(true, "Customer deleted successfully"));
        }
        [HttpGet("paged")]

        public async Task<IActionResult> GetPaged([FromQuery] PaginationFilter filter)
        {
            var result = await _cusSer.GetPagedAsync(filter);
            return Ok(result);
        }

    }
}
