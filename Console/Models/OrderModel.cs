namespace ConsoleApp.Models;

public class OrderModel
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTime OrderDate { get; set; }
    public AddressModel ShippingAddress { get; set; } = new();
    public List<OrderItemModel> OrderItems { get; set; } = [];
}
