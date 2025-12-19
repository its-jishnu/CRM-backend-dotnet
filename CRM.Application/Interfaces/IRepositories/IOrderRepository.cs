using CRM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Application.Interfaces.IRepositories
{
    public interface IOrderRepository
    {
        Task<int> AddOrderHeaderAsync(OrderHeader order);
        Task AddOrderItemAsync(OrderItem item);
        Task<OrderHeader> GetOrderByIdAsync(int id);
        Task<List<OrderHeader>> GetOrdersByCustomerIdAsync(int customerId);
        Task<bool> UpdateOrderStatusAsync(int id, string status);
        Task<bool> DeleteOrderAsync(int id);
    
        Task<List<OrderItem>> GetItemsByOrderIdAsync(int orderId);
    }
}
