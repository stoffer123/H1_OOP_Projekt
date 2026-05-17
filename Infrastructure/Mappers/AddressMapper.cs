using Domain.Models;
using Infrastructure.Entities;

namespace Infrastructure.Mappers;

public static class AddressMapper
{
    // Entity (EF) → Domain
    public static Address ToDomain(this AddressEntity entity) => new Address
    {
        Id          = entity.Id,
        City        = entity.City,
        Country     = entity.Country,
        PostalCode  = entity.PostalCode,
        State       = entity.State,
        StreetLine1 = entity.StreetLine1,
        StreetLine2 = entity.StreetLine2 ?? string.Empty,
    };

    // Domain → Entity (EF)
    public static AddressEntity ToEntity(this Address domain) => new AddressEntity
    {
        Id          = domain.Id,
        City        = domain.City,
        Country     = domain.Country,
        PostalCode  = domain.PostalCode,
        State       = domain.State,
        StreetLine1 = domain.StreetLine1,
        StreetLine2 = domain.StreetLine2,
    };
}
