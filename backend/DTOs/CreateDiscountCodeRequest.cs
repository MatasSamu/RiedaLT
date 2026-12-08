using System.ComponentModel.DataAnnotations;

namespace RiedaLT.Api.DTOs;

/// <summary>Discount settings used to generate a new discount code.</summary>
public sealed record CreateDiscountCodeRequest
{
    [Range(typeof(decimal), "1", "90")]
    public decimal Amount { get; init; }

    [Range(1, 100000)]
    public int? MaxUses { get; init; }

    public DateTimeOffset ValidFrom { get; init; }

    public DateTimeOffset ValidUntil { get; init; }
}
