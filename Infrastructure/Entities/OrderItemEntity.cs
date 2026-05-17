using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Entities
{
    public class OrderItemEntity
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
        public decimal PurchasePrice { get; set; }

        // Foreign keys
        public int OrderId { get; set; }
        public int ProductId { get; set; }

        // Navigation properties
        public OrderEntity Order { get; set; } = null!;
        public ProductEntity Product { get; set; } = null!;
    }
}
