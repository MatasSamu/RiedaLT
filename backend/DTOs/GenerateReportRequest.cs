namespace RiedaLT.Api.DTOs;

/// <summary>Report type, period and filters chosen in the report generation window.</summary>
public sealed record GenerateReportRequest
{
    /// <summary>1 – Užimtumo (reservations / occupancy), 2 – Finansinė.</summary>
    public int? ReportType { get; init; }

    /// <summary>First month of the period, format YYYY-MM.</summary>
    public string? PeriodFrom { get; init; }

    /// <summary>Last month of the period, format YYYY-MM.</summary>
    public string? PeriodTo { get; init; }

    /// <summary>Optional additional filter: a single car.</summary>
    public int? CarId { get; init; }

    /// <summary>Optional additional filter: car body type.</summary>
    public int? BodyTypeId { get; init; }

    /// <summary>Compare months and find the biggest change (needs at least 2 months).</summary>
    public bool CompareMonths { get; init; }
}
