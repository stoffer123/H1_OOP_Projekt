using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models.Order
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int ProductId{ get; set; } //Reference til et produkt
        public int Quantity { get; set; }
        public decimal PurchasePrice { get; set; } //Snapshot af pris på købstidspunkt

    }
}
