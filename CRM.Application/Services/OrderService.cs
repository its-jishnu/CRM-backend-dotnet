using CRM.Application.DTOs.Order;
using CRM.Application.Interfaces.IRepositories;
using CRM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Application.Services
{
    public class OrderService
    {
        private readonly IOrderRepository _repo;

        public OrderService(IOrderRepository repo)
        {
            _repo = repo;
        }
        public async Task<bool> CreateAsync(OrderHeader order, List<OrderItem> items)
        {
            // Save order header
            order.OrderDate = DateTime.Now;
            order.Status = "Pending";

            int orderId = await _repo.AddOrderHeaderAsync(order);

            // Save each order item
            foreach (var item in items)
            {
                item.OrderHeaderId = orderId;
                await _repo.AddOrderItemAsync(item);
            }

            return true;
        }
        public async Task<OrderHeader> GetByIdAsync(int id)
        {
            return await _repo.GetOrderByIdAsync(id);
        }

        public async Task<List<OrderHeader>> GetByCustomerAsync(int customerId)
        {
            return await _repo.GetOrdersByCustomerIdAsync(customerId);


        }
        public async Task<bool> UpdateStatusAsync(int id, string status, int roleId)
        {
            // Admin + Employee allowed
            if (roleId != 1 && roleId != 2)
                return false;

            return await _repo.UpdateOrderStatusAsync(id, status);
        }
        public async Task<bool> DeleteAsync(int id, int roleId)
        {
            // ONLY ADMIN CAN DELETE
            if (roleId != 1)
                return false;

            return await _repo.DeleteOrderAsync(id);
        }
        public async Task<List<OrderDisplayDTO>> GetDisplayByCustomerAsync(int customerId)
        {
            var headers = await _repo.GetOrdersByCustomerIdAsync(customerId);

            var result = new List<OrderDisplayDTO>();

            foreach (var header in headers)
            {
                var items = await _repo.GetItemsByOrderIdAsync(header.Id);

                result.Add(new OrderDisplayDTO
                {
                    Id = header.Id,
                    CustomerId = header.CustomerId,
                    TotalAmount = header.TotalAmount,
                    Status = header.Status,
                    OrderDate = header.OrderDate,
                    Items = items.Select(i => new OrderItemDisplayDTO
                    {
                        ProductName = i.ProductName,
                        Quantity = i.Quantity,
                        Price = i.Price
                    }).ToList()
                });
            }

            return result;
        }
    }
}
