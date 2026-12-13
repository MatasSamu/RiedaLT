namespace RiedaLT.Api.DTOs;

/// <summary>Account data shown in the account management window.</summary>
public sealed record AccountResponse(
    int Id,
    string UserType,
    string Role,
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    DateOnly? BirthDate,
    bool IsCurrentUser
);
