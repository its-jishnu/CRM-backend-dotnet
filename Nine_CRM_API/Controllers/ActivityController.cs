using AutoMapper;
using CRM.Application.DTOs.Activity;
using CRM.Application.DTOs.Common;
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
    public class ActivityController : Controller
    {
        private readonly ActivityService _act_ser;
        private readonly IMapper _mapper;

        public ActivityController(ActivityService activityService, IMapper mapper)
        {
            _act_ser = activityService;
            _mapper = mapper;
        }

        [HttpGet("lead/{leadId}")]
        public async Task<IActionResult> GetByLead(int leadId)
        {
            var activities = await _act_ser.GetByLeadIdAsync(leadId);
                var dto = _mapper.Map<List<ActivityDisplayDto>>(activities);

            //return Ok(dto);
            return Ok(ApiResponse<IEnumerable<ActivityDisplayDto>>
                .SuccessResult(dto));
        }


        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ActivityCreateDTO activitydto)
        {
            var activity = _mapper.Map<Activity>(activitydto);
            int userId = GetUserId();
            int roleId = GetRoleId();

            activity.CreatedByUserId = userId;

            var result = await _act_ser.AddAsync(activity, userId, roleId);
            //return result ? Ok() : BadRequest();
            if (!result)
                return BadRequest(ApiResponse<bool>.Fail("Failed to create activity"));

            return Ok(ApiResponse<bool>.SuccessResult(true, "Activity created successfully"));
        }


        [HttpPut]
        public async Task<IActionResult> Update(ActivityUpdateDTO activitydto)
        {
            var activity = _mapper.Map<Activity>(activitydto);
            int userId = GetUserId();
            int roleId = GetRoleId();

            var result = await _act_ser.UpdateAsync(activity, userId, roleId);
            //return result ? Ok() : BadRequest();
            if (!result)
                return BadRequest(ApiResponse<bool>.Fail("Failed to update activity"));

            return Ok(ApiResponse<bool>.SuccessResult(true, "Activity updated successfully"));
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "1,2")]
        public async Task<IActionResult> Delete(int id)
        {
            int userId = GetUserId();
            int roleId = GetRoleId();

            var result = await _act_ser.DeleteAsync(id, userId, roleId);
            //return result ? Ok() : BadRequest();
            if (!result)
                return BadRequest(ApiResponse<bool>.Fail("Failed to delete activity"));

            return Ok(ApiResponse<bool>.SuccessResult(true, "Activity deleted successfully"));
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
