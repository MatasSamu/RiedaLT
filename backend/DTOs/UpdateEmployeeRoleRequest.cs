using System.ComponentModel.DataAnnotations;

namespace RiedaLT.Api.DTOs;

/// <summary>Role to assign to an existing employee account.</summary>
public sealed record UpdateEmployeeRoleRequest
{
    [Required, RegularExpression("^(employee|admin)$")]
    public required string Role { get; init; }
}
