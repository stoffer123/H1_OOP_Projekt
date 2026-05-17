namespace API.Records;

public record AddressRecord(
    int     Id,
    string  City,
    string  Country,
    string  PostalCode,
    string  State,
    string  StreetLine1,
    string? StreetLine2
);
