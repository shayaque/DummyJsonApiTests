namespace DummyJsonApiTests.Models;

// Records give value equality (including nested records), so the user we send
// can be compared with the user echoed back in a single assertion.

public sealed record NewUser(
    string FirstName,
    string LastName,
    int Age,
    string Gender,
    Hair Hair,
    UserAddress Address);

public sealed record Hair(string Color, string Type);

public sealed record UserAddress(
    string Address,
    string City,
    string State,
    string StateCode,
    string PostalCode,
    Coordinates Coordinates,
    string Country);

public sealed record Coordinates(decimal Lat, decimal Lng);
