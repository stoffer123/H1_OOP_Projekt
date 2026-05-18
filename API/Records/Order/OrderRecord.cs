namespace API.Records.Order
{
    public record OrderRecord
    (
        int Id,
        DateTime OrderDate,
        int CustomerId,
        AddressRecord ShippingAddress,
        List<OrderItemRecord> OrderItems
    );
}
