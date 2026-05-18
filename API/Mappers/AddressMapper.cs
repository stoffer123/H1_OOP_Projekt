using API.Records;
using Domain.Models;

namespace API.Mappers;

public static class AddressMapper
{
    // Domain → Record (DTO)
    public static AddressRecord ToRecord(this Address domain) => new AddressRecord(
        Id:          domain.Id,
        City:        domain.City,
        Country:     domain.Country,
        PostalCode:  domain.PostalCode,
        State:       domain.State,
        StreetLine1: domain.StreetLine1,
        StreetLine2: domain.StreetLine2
    );

    // Record (DTO) → Domain
    public static Address ToDomain(this AddressRecord record) => new Address
    {
        Id          = record.Id,
        City        = record.City,
        Country     = record.Country,
        PostalCode  = record.PostalCode,
        State       = record.State,
        StreetLine1 = record.StreetLine1,
        StreetLine2 = record.StreetLine2 ?? string.Empty,
    };
}
