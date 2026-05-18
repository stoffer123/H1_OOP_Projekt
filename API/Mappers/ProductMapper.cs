using API.Records;
using Domain.Models;

namespace API.Mappers
{
    public static class ProductMapper
    {
        public static ProductRecord ToRecord(this Product domain) => new ProductRecord
        (
            Id: domain.Id,
            Name: domain.Name,
            Description: domain.Description,
            CurrentPrice: domain.CurrentPrice
        );

        public static Product ToDomain(this ProductRecord record) => new Product
        {
            Id = record.Id,
            Name = record.Name,
            Description = record.Description,
            CurrentPrice = record.CurrentPrice
        };
    }
}
