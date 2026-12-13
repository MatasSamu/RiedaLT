namespace RiedaLT.Api.DTOs;

/// <summary>A newsletter that has been saved to the database.</summary>
public sealed record NewsletterResponse(
    int Id,
    string Topic,
    string Title,
    string Text,
    DateOnly Date,
    string Author
);
