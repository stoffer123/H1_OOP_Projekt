using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models.Order
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public int CustomerId { get; set; }
        public Address ShippingAddress { get; set; }
        public List<OrderItem> OrderItems { get; set; }
    }
}
