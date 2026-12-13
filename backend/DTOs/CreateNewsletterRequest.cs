namespace RiedaLT.Api.DTOs;

/// <summary>
/// Newsletter data entered by the administrator (create or edit).
/// Validated by the newsletter controller, so fields are nullable here.
/// </summary>
public sealed record CreateNewsletterRequest
{
    public string? Topic { get; init; }

    public string? Title { get; init; }

    public string? Text { get; init; }
}
