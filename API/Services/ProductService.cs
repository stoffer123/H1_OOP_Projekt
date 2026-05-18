using API.Mappers;
using API.Records;
using Domain.Interfaces;

namespace API.Services
{
    public class ProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<ProductRecord?> GetByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            return product is null ? null : product.ToRecord();
        }

        public async Task<IEnumerable<ProductRecord>> GetAllAsync()
        {
            var products = await _repository.GetAllAsync();
            return products.Select(p => p.ToRecord());
        }

        public async Task<ProductRecord> CreateAsync(ProductRecord request)
        {
            var domain = request.ToDomain();
            var created = await _repository.AddAsync(domain);
            return created.ToRecord();
        }

        public async Task<ProductRecord?> UpdateAsync(int id, ProductRecord request)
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
}
