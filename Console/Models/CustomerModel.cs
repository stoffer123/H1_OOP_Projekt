namespace ConsoleApp.Models;

public class CustomerModel
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public AddressModel HomeAddress { get; set; } = new();
}
