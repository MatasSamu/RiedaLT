namespace RiedaLT.Api.DTOs;

/// <summary>Discount code details shown to administrators.</summary>
public sealed record DiscountCodeResponse(
    int Id,
    string Code,
    decimal Amount,
    DateTimeOffset ValidFrom,
    DateTimeOffset ValidUntil,
    string Type,
    int? MaxUses,
    bool Active,
    int Uses
);
