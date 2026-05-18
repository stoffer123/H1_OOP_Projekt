namespace API.Records.Order
{
    public record OrderItemRecord
    (
        int Id,
        int ProductId,
        int Quantity,
        decimal PurchasePrice
    );
}
