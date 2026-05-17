using Domain.Models.Order;
using Infrastructure.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Mappers
{
    public static class OrderItemMapper
    {
        public static OrderItem ToDomain(this OrderItemEntity entity) => new OrderItem
        {
            Id = entity.Id,
            ProductId = entity.ProductId,
            PurchasePrice = entity.PurchasePrice,
            Quantity = entity.Quantity
        };

        public static OrderItemEntity ToEntity(this OrderItem domain) => new OrderItemEntity
        {
            Id = domain.Id,
            ProductId = domain.ProductId,
            PurchasePrice = domain.PurchasePrice,
            Quantity = domain.Quantity
        };

    }
}
