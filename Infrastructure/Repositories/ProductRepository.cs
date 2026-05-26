using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly IDbContextFactory<AppDbContext> _factory;

        public ProductRepository(IDbContextFactory<AppDbContext> factory)
        {
            _factory = factory;
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            using var _context = _factory.CreateDbContext();
            var entity = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id);

            return entity is null ? null : entity.ToDomain();
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            using var _context = _factory.CreateDbContext();
            var entities = await _context.Products
                .ToListAsync();

            return entities.Select(p => p.ToDomain());
        }

        public async Task<Product> AddAsync(Product product)
        {
            using var _context = _factory.CreateDbContext();
            var entity = product.ToEntity();

            _context.Products.Add(entity);
            await _context.SaveChangesAsync();

            // Returnér domain-objekt med den nye database-genererede Id
            return entity.ToDomain();
        }

        public async Task<Product> UpdateAsync(Product product)
        {
            using var _context = _factory.CreateDbContext();
            var entity = product.ToEntity();

            _context.Products.Update(entity);
            await _context.SaveChangesAsync();

            return entity.ToDomain();
        }

        public async Task DeleteAsync(int id)
        {
            using var _context = _factory.CreateDbContext();
            var entity = await _context.Products.FindAsync(id);

            if (entity is not null)
            {
                _context.Products.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
