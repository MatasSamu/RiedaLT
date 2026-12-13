namespace RiedaLT.Api.DTOs;

public sealed record ReportOption(int Id, string Name);

/// <summary>Car option with its body type, so the form can preselect it.</summary>
public sealed record ReportCarOption(int Id, string Name, int BodyTypeId);

/// <summary>Options needed to render the report generation form.</summary>
public sealed record ReportGenerationFormResponse(
    IReadOnlyList<ReportOption> ReportTypes,
    IReadOnlyList<ReportCarOption> Cars,
    IReadOnlyList<ReportOption> BodyTypes
);

/// <summary>One saved report in the report list window.</summary>
public sealed record ReportListItemResponse(
    int Id,
    string Title,
    int TypeId,
    string TypeName,
    DateOnly CreatedAt,
    DateOnly? PeriodFrom,
    DateOnly? PeriodTo,
    string CreatedBy
);

/// <summary>Full data of a saved report.</summary>
public sealed record ReportDetailsResponse(
    int Id,
    string Title,
    int TypeId,
    string TypeName,
    DateOnly CreatedAt,
    DateOnly? PeriodFrom,
    DateOnly? PeriodTo,
    string CreatedBy,
    ReportContent? Content
);

/// <summary>Calculated report data stored in the ataskaita.turinys column (JSON).</summary>
public sealed record ReportContent
{
    public ReportFilters Filters { get; init; } = new();

    public IReadOnlyList<ReportMonthResult> Months { get; init; } = [];

    public ReportBiggestChange? BiggestChange { get; init; }
}

public sealed record ReportFilters
{
    public int? CarId { get; init; }

    public string? CarName { get; init; }

    public int? BodyTypeId { get; init; }

    public string? BodyTypeName { get; init; }

    public bool CompareMonths { get; init; }

    public int CarCount { get; init; }
}

/// <summary>Results calculated for one month of the period.</summary>
public sealed record ReportMonthResult
{
    /// <summary>Month in YYYY-MM format.</summary>
    public required string Month { get; init; }

    public int? OccupiedDays { get; init; }

    public decimal? OccupancyPercent { get; init; }

    public decimal? PaymentsSum { get; init; }

    public int? PaymentsCount { get; init; }

    public decimal? AveragePayment { get; init; }
}

/// <summary>The biggest change between two neighbouring months.</summary>
public sealed record ReportBiggestChange(
    string FromMonth,
    string ToMonth,
    string Metric,
    decimal FromValue,
    decimal ToValue,
    decimal Change,
    decimal? ChangePercent
);
