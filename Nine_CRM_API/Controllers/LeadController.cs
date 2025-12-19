using AutoMapper;
using CRM.Application.DTOs.Common;
using CRM.Application.DTOs.Lead;
using CRM.Application.Services;
using CRM.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Nine_CRM_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeadController : Controller
    {
        private readonly LeadService _leadService;
        private readonly IMapper _mapper;
        public LeadController(LeadService leadService, IMapper mapper)
        {
            _leadService = leadService;
            _mapper = mapper;   
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);
            var roleId = int.Parse(User.FindFirst(ClaimTypes.Role).Value);

            var lead = await _leadService.GetByIdAsync(id, userId, roleId);
            //return Ok(lead);
            if (lead == null)
                return NotFound(ApiResponse<LeadDisplayDto>.Fail("Lead not found"));

            var dto = _mapper.Map<LeadDisplayDto>(lead);

            return Ok(ApiResponse<LeadDisplayDto>.SuccessResult(dto));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);
            var roleId = int.Parse(User.FindFirst(ClaimTypes.Role).Value);

            var leads = await _leadService.GetAllAsync(userId, roleId);
            //return Ok(leads);
            var dto = _mapper.Map<List<LeadDisplayDto>>(leads);

            return Ok(ApiResponse<IEnumerable<LeadDisplayDto>>.SuccessResult(dto));
        }

        [HttpPost]
        public async Task<IActionResult> Add(LeadCreateDTO leaddto)
        {
            var lead = _mapper.Map<Lead>(leaddto);
            var userId = int.Parse(User.FindFirst("UserId").Value);
            var roleId = int.Parse(User.FindFirst(ClaimTypes.Role).Value);

            var result = await _leadService.AddAsync(lead, userId, roleId);
            //return result ? Ok() : BadRequest();
            if (!result)
                return BadRequest(ApiResponse<bool>.Fail("Failed to create lead"));

            return Ok(ApiResponse<bool>.SuccessResult(true, "Lead created successfully"));
        }

        [HttpPut]
        public async Task<IActionResult> Update(LeadUpdateDTO leaddto)
        {
            var leaddata = _mapper.Map<Lead>(leaddto);

            var userId = int.Parse(User.FindFirst("UserId").Value);
            var roleId = int.Parse(User.FindFirst(ClaimTypes.Role).Value);

            var result = await _leadService.UpdateAsync(leaddata, userId, roleId);
            //return result ? Ok() : BadRequest();
            if (!result)
                return BadRequest(ApiResponse<bool>.Fail("Failed to update lead"));

            return Ok(ApiResponse<bool>.SuccessResult(true, "Lead updated successfully"));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);
            var roleId = int.Parse(User.FindFirst(ClaimTypes.Role).Value);

            var result = await _leadService.DeleteAsync(id, userId, roleId);
            //return result ? Ok() : BadRequest();
            return Ok(ApiResponse<bool>.SuccessResult(true, "Lead deleted successfully"));

        }

        [HttpPut("{leadId}/assign/{userId}")]
        public async Task<IActionResult> Assign(int leadId, int userId)
        {
            var currentUserId = int.Parse(User.FindFirst("UserId").Value);
            var roleId = int.Parse(User.FindFirst(ClaimTypes.Role).Value);

            var result = await _leadService.AssignLeadAsync(leadId, userId, currentUserId, roleId);
            //return result ? Ok() : BadRequest();
            if (!result)
                return BadRequest(ApiResponse<bool>.Fail("Cannot assign lead"));

            return Ok(ApiResponse<bool>.SuccessResult(true, "Lead assigned successfully"));
        }

        [HttpPut("{leadId}/next")]
        public async Task<IActionResult> Next(int leadId)
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);
            var roleId = int.Parse(User.FindFirst(ClaimTypes.Role).Value);

            var result = await _leadService.MoveToNextStageAsync(leadId, userId, roleId);
            //return result ? Ok() : BadRequest();
            if (!result)
                return BadRequest(ApiResponse<bool>.Fail("Cannot move lead to next stage"));

            return Ok(ApiResponse<bool>.SuccessResult(true, "Lead moved to next stage"));
        }

        [HttpPut("{leadId}/won/{revenue}")]
        public async Task<IActionResult> MarkWon(int leadId, decimal revenue)
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);
            var roleId = int.Parse(User.FindFirst(ClaimTypes.Role).Value);

            var result = await _leadService.MarkAsWonAsync(leadId, revenue, userId, roleId);
            //return result ? Ok() : BadRequest();
            if (!result)
                return BadRequest(ApiResponse<bool>.Fail("Cannot mark lead as won"));

            return Ok(ApiResponse<bool>.SuccessResult(true, "Lead marked as WON"));
        }

        [HttpPut("{leadId}/lost")]
        public async Task<IActionResult> MarkLost(int leadId, string reason)
        {
            var userId = int.Parse(User.FindFirst("UserId").Value);
            var roleId = int.Parse(User.FindFirst(ClaimTypes.Role).Value);

            var result = await _leadService.MarkAsLostAsync(leadId, reason, userId, roleId);
            //return result ? Ok() : BadRequest();
            if (!result)
                return BadRequest(ApiResponse<bool>.Fail("Cannot mark lead as lost"));

            return Ok(ApiResponse<bool>.SuccessResult(true, "Lead marked as LOST"));
        }
        private int GetUserId()
        {
            return int.Parse(User.FindFirst("UserId").Value);
        }

        private int GetRoleId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.Role).Value);
        }
    }
}
