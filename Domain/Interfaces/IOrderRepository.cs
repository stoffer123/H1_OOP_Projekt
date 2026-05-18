using Domain.Models.Order;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order?> GetByIdAsync(int id);
        Task<IEnumerable<Order>> GetAllAsync();
        Task<Order> AddAsync(Order order);
        Task DeleteAsync(int id);
        Task<IEnumerable<Order>> GetByCustomerIdAsync(int customerId);
    }
}
