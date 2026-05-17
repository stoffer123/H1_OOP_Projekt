using Domain.Models;
using Infrastructure.Entities;

namespace Infrastructure.Mappers;

public static class CustomerMapper
{
    // Entity (EF) → Domain
    public static Customer ToDomain(this CustomerEntity entity) => new Customer
    {
        Id          = entity.Id,
        FirstName   = entity.FirstName,
        LastName    = entity.LastName,
        Email       = entity.Email,
        HomeAddress = entity.HomeAddress.ToDomain(),
    };

    // Domain → Entity (EF)
    public static CustomerEntity ToEntity(this Customer domain) => new CustomerEntity
    {
        Id              = domain.Id,
        FirstName       = domain.FirstName,
        LastName        = domain.LastName,
        Email           = domain.Email,
        HomeAddressId   = domain.HomeAddress.Id,
        HomeAddress     = domain.HomeAddress.ToEntity(),
    };
}
