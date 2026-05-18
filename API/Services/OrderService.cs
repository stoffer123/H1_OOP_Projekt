using API.Mappers;
using API.Records;
using API.Records.Order;
using Domain.Interfaces;

namespace API.Services
{
    public class OrderService
    {
        private readonly IOrderRepository _repository;

        public OrderService(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task<OrderRecord?> GetByIdAsync(int id)
        {
            var order = await _repository.GetByIdAsync(id);
            return order is null ? null : order.ToRecord();
        }

        public async Task<IEnumerable<OrderRecord>> GetAllAsync()
        {
            var order = await _repository.GetAllAsync();
            return order.Select(o => o.ToRecord());
        }

        public async Task<OrderRecord> CreateAsync(OrderRecord request)
        {
            var domain = request.ToDomain();
            var created = await _repository.AddAsync(domain);
            return created.ToRecord();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing is null) return false;

            await _repository.DeleteAsync(id);
            return true;
        }

        public async Task<IEnumerable<OrderRecord>> GetByCustomerIdAsync(int customerId)
        {
            var orders = await _repository.GetByCustomerIdAsync(customerId);
            return orders.Select(o => o.ToRecord());
        }
    }
}
