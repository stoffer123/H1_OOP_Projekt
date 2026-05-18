using API.Records.Order;
using Domain.Models.Order;

namespace API.Mappers
{
    public static class OrderMapper
    {
        public static OrderRecord ToRecord(this Order domain) => new OrderRecord
        (
            Id: domain.Id,
            OrderDate: domain.OrderDate,
            CustomerId: domain.CustomerId,
            ShippingAddress: domain.ShippingAddress.ToRecord(),
            OrderItems: domain.OrderItems.Select(oi => oi.ToRecord()).ToList()
        );

        public static Order ToDomain(this OrderRecord record) => new Order
        {
            Id = record.Id,
            OrderDate = record.OrderDate,
            CustomerId = record.CustomerId,
            ShippingAddress = record.ShippingAddress.ToDomain(),
            OrderItems = record.OrderItems.Select(oi => oi.ToDomain()).ToList()
        };
    }
}
