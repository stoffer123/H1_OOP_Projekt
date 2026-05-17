namespace API.Records;

public record CustomerRecord(
    int           Id,
    string        FirstName,
    string        LastName,
    string        Email,
    AddressRecord HomeAddress
);
