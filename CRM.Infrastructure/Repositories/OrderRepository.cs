using CRM.Application.Interfaces.IRepositories;
using CRM.Domain.Entities;
using CRM.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace CRM.Infrastructure.Repositories
{
    public class OrderRepository:IOrderRepository
    {
        private readonly CRMDbContext _dbcon;
        public OrderRepository(CRMDbContext dbcon)
        {
            _dbcon = dbcon;
        }
        public async Task<int> AddOrderHeaderAsync(OrderHeader order)
        {
            var result = await _dbcon.OrderHeaders
                .FromSqlRaw("EXEC sp_AddOrderHeader @p0, @p1, @p2, @p3",
                    order.CustomerId,
                    order.OrderDate,
                    order.TotalAmount,
                    order.Status)
                .ToListAsync();

            return result.First().Id;
        }


        public async Task AddOrderItemAsync(OrderItem item)
        {
            await _dbcon.Database.ExecuteSqlRawAsync(
                "EXEC sp_AddOrderItem @p0, @p1, @p2, @p3",
                item.OrderHeaderId,
                item.ProductName,
                item.Quantity,
                item.Price
            );
        }

        public async Task<OrderHeader> GetOrderByIdAsync(int id)
        {
            //var result= await _dbcon.OrderHeaders
            //    .FromSqlRaw("EXEC sp_GetOrderById @p0", id)
            //    .ToListAsync();
            //return result.FirstOrDefault();
            var header = await _dbcon.OrderHeaders
      .FromSqlRaw("EXEC sp_GetOrderById @p0", id)
      .ToListAsync();

            var headers = header.FirstOrDefault();
            if (header == null)
                return null;

            // Load related items
            headers.Items = await _dbcon.OrderItems
                .FromSqlRaw("EXEC sp_GetOrderItemsByOrderId @p0", id)
                .ToListAsync();

            return headers;
        }

        public async Task<List<OrderHeader>> GetOrdersByCustomerIdAsync(int customerId)
        {
            return await _dbcon.OrderHeaders
                .FromSqlRaw("EXEC sp_GetOrdersByCustomerId @p0", customerId)
                .ToListAsync();
        }

        public async Task<bool> UpdateOrderStatusAsync(int id, string status)
        {
            var rows = await _dbcon.Database.ExecuteSqlRawAsync(
                "EXEC sp_UpdateOrderHeader @p0, @p1",
                id, status
            );

            return rows > 0;
        }

        //https://github.com/its-jishnu/CRM-frontend-angular

        public async Task<bool> DeleteOrderAsync(int id)
        {
            var rows = await _dbcon.Database.ExecuteSqlRawAsync(
                "EXEC sp_DeleteOrder @p0",
                id
            );

            return rows > 0;
        }
        public async Task<List<OrderItem>> GetItemsByOrderIdAsync(int orderId)
        {
            return await _dbcon.OrderItems
                .FromSqlRaw("EXEC sp_GetOrderItemsByOrderId @p0", orderId)
                .ToListAsync();
        }
     
    }
}
