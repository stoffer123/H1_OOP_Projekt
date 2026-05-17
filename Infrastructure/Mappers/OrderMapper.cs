using Domain.Models.Order;
using Infrastructure.Entities;

namespace Infrastructure.Mappers
{
    public static class OrderMapper
    {
        public static Order ToDomain(this OrderEntity entity) => new Order
        {
            Id = entity.Id,
            CustomerId = entity.CustomerId,
            OrderDate = entity.OrderDate,
            ShippingAddress = entity.ShippingAddress.ToDomain(),
            OrderItems = entity.OrderItems.Select(oi => oi.ToDomain()).ToList()
        };

        public static OrderEntity ToEntity(this Order domain) => new OrderEntity
        {
            Id = domain.Id,
            CustomerId = domain.CustomerId,
            OrderDate = domain.OrderDate,
            ShippingAddress = domain.ShippingAddress.ToEntity(),
            ShippingAddressId = domain.ShippingAddress.Id,
            OrderItems = domain.OrderItems.Select(oi => oi.ToEntity()).ToList()
        };
    }
}
