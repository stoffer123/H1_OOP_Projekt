namespace Infrastructure.Entities
{
    public class OrderEntity
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }

        // Foreign keys
        public int CustomerId { get; set; }
        public int ShippingAddressId { get; set; }

        // Navigation properties
        public AddressEntity ShippingAddress { get; set; } = null!;
        public List<OrderItemEntity> OrderItems { get; set; } = [];
    }
}