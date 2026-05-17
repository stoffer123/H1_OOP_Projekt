using Domain.Models;
using Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Mappers
{
    public static class ProductMapper
    {
        public static Product ToDomain(this ProductEntity entity) => new Product
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            CurrentPrice = entity.CurrentPrice
        };

        public static ProductEntity ToEntity(this Product domain) => new ProductEntity
        {
            Id = domain.Id,
            Name = domain.Name,
            Description = domain.Description,
            CurrentPrice = domain.CurrentPrice
        };
    }
}
