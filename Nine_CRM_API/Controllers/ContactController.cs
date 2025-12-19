using AutoMapper;
using CRM.Application.DTOs.Common;
using CRM.Application.DTOs.Contact;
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
    public class ContactController : Controller
    {
        private readonly IMapper _mapper;
        private readonly ContactService _contactService;
        public ContactController(ContactService contactService, IMapper mapper)
        {
            _contactService = contactService;
            _mapper = mapper;
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var contact = await _contactService.GetByIdAsync(id);
            var dto = _mapper.Map<ContactDisplayDto>(contact);
            //return Ok(dto);
            return Ok(ApiResponse<ContactDisplayDto>.SuccessResult(dto));
        }

        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetByCustomerId(int customerId)
        {
            var contacts = await _contactService.GetByCustomerIdAsync(customerId);
            var dto = _mapper.Map<List<ContactDisplayDto>>(contacts);
            //return Ok(dto);
            return Ok(ApiResponse<IEnumerable<ContactDisplayDto>>.SuccessResult(dto));
        }

        [HttpPost]
        public async Task<IActionResult> Add(CreateContactDto dto)
        {
            var entity = _mapper.Map<Contact>(dto);

            var result = await _contactService.AddAsync(entity);
            //return result ? Ok("Contact created") : BadRequest();
            if (!result)
                return BadRequest(ApiResponse<bool>.Fail("Failed to create contact"));

            return Ok(ApiResponse<bool>.SuccessResult(true, "Contact created successfully"));
        }

        [HttpPut]
        public async Task<IActionResult> Update(UpdateContactDto dto)
        {
            var entity = _mapper.Map<Contact>(dto);

            var result = await _contactService.UpdateAsync(entity);
            //return result ? Ok("Contact updated") : BadRequest();
            if (!result)
                return BadRequest(ApiResponse<bool>.Fail("Failed to update contact"));

            return Ok(ApiResponse<bool>.SuccessResult(true, "Contact updated successfully"));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "1")]
        public async Task<IActionResult> Delete(int id)
        {
            int roleId = int.Parse(User.FindFirst(ClaimTypes.Role).Value);

            var result = await _contactService.DeleteAsync(id, roleId);
            //return result ? Ok("Contact deleted") : BadRequest();
            if (!result)
                return BadRequest(ApiResponse<bool>.Fail("Failed to delete contact"));

            return Ok(ApiResponse<bool>.SuccessResult(true, "Contact deleted successfully"));
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged([FromQuery] PaginationFilter filter)
        {
            var result = await _contactService.GetPagedAsync(filter);
            //return Ok(result);
            return Ok(ApiResponse<PagedResponse<Contact>>.SuccessResult(result));
        }

    }
}
