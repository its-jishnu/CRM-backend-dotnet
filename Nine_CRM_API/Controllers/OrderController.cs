using AutoMapper;
using CRM.Application.DTOs.Common;
using CRM.Application.DTOs.Order;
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
    public class OrderController : Controller
    {
        private readonly OrderService _orderService;
        private readonly IMapper _mapper;
        public OrderController(OrderService orderService,IMapper mapper)
        {
         _orderService = orderService;   
            _mapper=mapper;
        }
        [Authorize(Roles = "1,2")]
        [HttpPost]
        public async Task<IActionResult> Create(OrderCreateDTO dto)
        {
            var orderHeader = _mapper.Map<OrderHeader>(dto);
            var items = _mapper.Map<List<OrderItem>>(dto.Items);

            var result = await _orderService.CreateAsync(orderHeader, items);

            //return result ? Ok("Order created") : BadRequest("Order creation failed");
            if (!result)
                return BadRequest(ApiResponse<bool>.Fail("Order creation failed"));

            return Ok(ApiResponse<bool>.SuccessResult(true, "Order created successfully"));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var order = await _orderService.GetByIdAsync(id);
            //return Ok(_mapper.Map<OrderDisplayDTO>(order));
            if (order == null)
                return NotFound(ApiResponse<OrderDisplayDTO>.Fail("Order not found"));

            var dto = _mapper.Map<OrderDisplayDTO>(order);

            return Ok(ApiResponse<OrderDisplayDTO>.SuccessResult(dto));
        }

        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetByCustomer(int customerId)
        {
            //var orders = await _orderService.GetByCustomerAsync(customerId);
            var orders = await _orderService.GetDisplayByCustomerAsync(customerId);
            //return Ok(_mapper.Map<List<OrderDisplayDTO>>(orders));
            var dto = _mapper.Map<List<OrderDisplayDTO>>(orders);

            return Ok(ApiResponse<IEnumerable<OrderDisplayDTO>>.SuccessResult(dto));
        }

        [Authorize(Roles = "1,2")] // Admin + Employee
        [HttpPut("status")]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            int roleId = int.Parse(User.FindFirst(ClaimTypes.Role).Value);

            var result = await _orderService.UpdateStatusAsync(id, status, roleId);

            //return result ? Ok("Order updated") : BadRequest("Cannot update order");
            if (!result)
                return BadRequest(ApiResponse<bool>.Fail("Cannot update order status"));

            return Ok(ApiResponse<bool>.SuccessResult(true, "Order status updated successfully"));
        }
        [Authorize(Roles = "1")] // Only Admin
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            int roleId = int.Parse(User.FindFirst(ClaimTypes.Role).Value);

            var result = await _orderService.DeleteAsync(id, roleId);

            //return result ? Ok("Order deleted") : BadRequest("Cannot delete order");
            if (!result)
                return BadRequest(ApiResponse<bool>.Fail("Cannot delete order"));

            return Ok(ApiResponse<bool>.SuccessResult(true, "Order deleted successfully"));
        }
    }
}
