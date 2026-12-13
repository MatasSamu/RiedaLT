namespace RiedaLT.Api.DTOs;

/// <summary>
/// Changed account data. Fields are validated by the account controller
/// ("Tikrinti pakeistų duomenų formatą"), so they are nullable here.
/// </summary>
public sealed record UpdateAccountRequest
{
    public string? FirstName { get; init; }

    public string? LastName { get; init; }

    public string? Email { get; init; }

    public string? Phone { get; init; }

    /// <summary>Required for customer accounts, ignored for employees.</summary>
    public DateOnly? BirthDate { get; init; }

    /// <summary>Optional. Leave empty to keep the current password.</summary>
    public string? NewPassword { get; init; }
}
