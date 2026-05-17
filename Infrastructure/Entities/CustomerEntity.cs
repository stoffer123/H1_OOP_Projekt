namespace Infrastructure.Entities;

public class CustomerEntity
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    // Foreign key + navigation property til HomeAddress
    public int HomeAddressId { get; set; }
    public AddressEntity HomeAddress { get; set; } = null!;
}
