using CRM.Application.DTOs.Common;
using CRM.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Nine_CRM_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly DashboardService _ser;
        public DashboardController(DashboardService servi)
        {
            _ser = servi;
        }
        [HttpGet("stats")]
        [Authorize(Roles = "1,2")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var result = await _ser.GetStatsAsync();
            //return Ok(result);
            if (result == null)
                return BadRequest(ApiResponse<object>.Fail("Unable to fetch dashboard stats"));

            return Ok(ApiResponse<object>.SuccessResult(result));
        
        }
    }
}
