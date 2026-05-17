using API.Records;
using Domain.Models;

namespace API.Mappers;

public static class CustomerMapper
{
    // Domain → Record (DTO)
    public static CustomerRecord ToRecord(Customer domain) => new CustomerRecord(
        Id:          domain.Id,
        FirstName:   domain.FirstName,
        LastName:    domain.LastName,
        Email:       domain.Email,
        HomeAddress: AddressMapper.ToRecord(domain.HomeAddress)
    );

    // Record (DTO) → Domain
    public static Customer ToDomain(CustomerRecord record) => new Customer
    {
        Id          = record.Id,
        FirstName   = record.FirstName,
        LastName    = record.LastName,
        Email       = record.Email,
        HomeAddress = AddressMapper.ToDomain(record.HomeAddress),
    };
}
