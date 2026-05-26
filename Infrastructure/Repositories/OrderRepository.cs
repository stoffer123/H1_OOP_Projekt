using Domain.Interfaces;
using Domain.Models.Order;
using Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly IDbContextFactory<AppDbContext> _factory;

        public OrderRepository(IDbContextFactory<AppDbContext> factory)
        {
            _factory = factory;
        }

        public async Task<Order> AddAsync(Order order)
        {
            using var _context = _factory.CreateDbContext();
            var entity = order.ToEntity();

            _context.Orders.Add(entity);
            await _context.SaveChangesAsync();

            return entity.ToDomain();
        }

        public async Task DeleteAsync(int id)
        {
            using var _context = _factory.CreateDbContext();
            var entity = await _context.Orders.FindAsync(id);

            if(entity is not null)
            {
                _context.Orders.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            using var _context = _factory.CreateDbContext();
            var entities = await _context.Orders
                .Include(o => o.ShippingAddress)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .ToListAsync();

            return entities.Select(o => o.ToDomain());
        }

        public async Task<IEnumerable<Order>> GetByCustomerIdAsync(int customerId)
        {
            using var _context = _factory.CreateDbContext();
            var entities = await _context.Orders
                .Where(o => o.CustomerId == customerId)
                .Include(o => o.ShippingAddress)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .ToListAsync();

            return entities.Select(o => o.ToDomain());
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            using var _context = _factory.CreateDbContext();
            var entity = await _context.Orders
                .Include(o => o.ShippingAddress)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            return entity is null ? null : entity.ToDomain();
        }
    }
}
