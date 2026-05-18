using API.Records.Order;
using Domain.Models.Order;

namespace API.Mappers
{
    public static class OrderItemMapper
    {
        public static OrderItemRecord ToRecord(this OrderItem domain) => new OrderItemRecord
        (
            Id: domain.Id,
            ProductId: domain.ProductId,
            Quantity: domain.Quantity,
            PurchasePrice: domain.PurchasePrice
        );

        public static OrderItem ToDomain(this OrderItemRecord record) => new OrderItem
        {
            Id = record.Id,
            ProductId = record.ProductId,
            Quantity = record.Quantity,
            PurchasePrice = record.PurchasePrice
        };
    }
}
