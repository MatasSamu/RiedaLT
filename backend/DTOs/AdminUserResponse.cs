namespace RiedaLT.Api.DTOs;

/// <summary>Account details shown on the administrator user-management page.</summary>
public sealed record AdminUserResponse(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    string UserType,
    string Role
);
