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
        return customer is null ? null : CustomerMapper.ToRecord(customer);
    }

    public async Task<IEnumerable<CustomerRecord>> GetAllAsync()
    {
        var customers = await _repository.GetAllAsync();
        return customers.Select(CustomerMapper.ToRecord);
    }

    public async Task<CustomerRecord> CreateAsync(CustomerRecord request)
    {
        var domain = CustomerMapper.ToDomain(request);
        var created = await _repository.AddAsync(domain);
        return CustomerMapper.ToRecord(created);
    }

    public async Task<CustomerRecord?> UpdateAsync(int id, CustomerRecord request)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null) return null;

        var domain = CustomerMapper.ToDomain(request);
        var updated = await _repository.UpdateAsync(domain);
        return CustomerMapper.ToRecord(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null) return false;

        await _repository.DeleteAsync(id);
        return true;
    }
}
