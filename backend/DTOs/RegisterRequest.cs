using System.ComponentModel.DataAnnotations;

namespace RiedaLT.Api.DTOs;

/// <summary>Information required to create a customer account.</summary>
public sealed record RegisterRequest
{
    [Required, StringLength(255)]
    public required string FirstName { get; init; }

    [Required, StringLength(255)]
    public required string LastName { get; init; }

    [Required, EmailAddress, StringLength(255)]
    public required string Email { get; init; }

    [Required, StringLength(20)]
    public required string Phone { get; init; }

    [Required]
    public required DateOnly BirthDate { get; init; }

    [Required, MinLength(8, ErrorMessage = "Slaptažodį turi sudaryti bent 8 simboliai."), MaxLength(128)]
    public required string Password { get; init; }
}
