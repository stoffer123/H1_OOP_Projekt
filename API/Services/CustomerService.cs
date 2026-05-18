using API.Mappers;
using API.Records;
using Domain.Interfaces;
using Domain.Models;

namespace API.Services;

public class CustomerService
{
    private readonly ICustomerRepository _repository;

    public CustomerService(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<CustomerRecord?> GetByIdAsync(int id)
    {
        var customer = await _repository.GetByIdAsync(id);
        return customer is null ? null : customer.ToRecord();
    }

    public async Task<IEnumerable<CustomerRecord>> GetAllAsync()
    {
        var customers = await _repository.GetAllAsync();
        return customers.Select(cm => cm.ToRecord());
    }

    public async Task<CustomerRecord> CreateAsync(CustomerRecord request)
    {
        var domain = request.ToDomain();
        var created = await _repository.AddAsync(domain);
        return created.ToRecord();
    }

    public async Task<CustomerRecord?> UpdateAsync(int id, CustomerRecord request)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null) return null;

        var domain = request.ToDomain();
        var updated = await _repository.UpdateAsync(domain);
        return updated.ToRecord();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null) return false;

        await _repository.DeleteAsync(id);
        return true;
    }
}
