using API.Records;
using Domain.Models;

namespace API.Mappers;

public static class CustomerMapper
{
    // Domain → Record (DTO)
    public static CustomerRecord ToRecord(this Customer domain) => new CustomerRecord(
        Id:          domain.Id,
        FirstName:   domain.FirstName,
        LastName:    domain.LastName,
        Email:       domain.Email,
        HomeAddress: domain.HomeAddress.ToRecord()
    );

    // Record (DTO) → Domain
    public static Customer ToDomain(this CustomerRecord record) => new Customer
    {
        Id          = record.Id,
        FirstName   = record.FirstName,
        LastName    = record.LastName,
        Email       = record.Email,
        HomeAddress = record.HomeAddress.ToDomain(),
    };
}
