using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _context;

    public CustomerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        var entity = await _context.Customers
            .Include(c => c.HomeAddress)   // Husk at loade navigations-property!
            .FirstOrDefaultAsync(c => c.Id == id);

        return entity is null ? null : entity.ToDomain();
    }

    public async Task<IEnumerable<Customer>> GetAllAsync()
    {
        var entities = await _context.Customers
            .Include(c => c.HomeAddress)
            .ToListAsync();

        return entities.Select(c => c.ToDomain());
    }

    public async Task<Customer> AddAsync(Customer customer)
    {
        var entity = customer.ToEntity();

        _context.Customers.Add(entity);
        await _context.SaveChangesAsync();

        // Returnér domain-objekt med den nye database-genererede Id
        return entity.ToDomain();
    }

    public async Task<Customer> UpdateAsync(Customer customer)
    {
        var entity = customer.ToEntity();

        _context.Customers.Update(entity);
        await _context.SaveChangesAsync();

        return entity.ToDomain();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Customers.FindAsync(id);

        if (entity is not null)
        {
            _context.Customers.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
