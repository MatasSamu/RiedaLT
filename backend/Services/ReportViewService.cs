using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RiedaLT.Api.Data;
using RiedaLT.Api.DTOs;
using RiedaLT.Api.Models;

namespace RiedaLT.Api.Services;

/// <summary>
/// AKD control class "Ataskaitų peržiūros valdiklis": reads saved reports
/// (entity "Ataskaita").
/// </summary>
public sealed class ReportViewService(RiedaLtContext db)
{
    // 2–3: Paprašyti išsaugotų ataskaitų sąrašo / Grąžinti ataskaitų sąrašą
    public async Task<IReadOnlyList<ReportListItemResponse>> GetListAsync(
        CancellationToken cancellationToken)
    {
        var reports = await db.Set<Ataskaita>()
            .AsNoTracking()
            .OrderByDescending(report => report.Data)
            .ThenByDescending(report => report.IdAtaskaita)
            .Select(report => new
            {
                report.IdAtaskaita,
                report.Pavadinimas,
                report.Tipas,
                TypeName = report.TipasNavigation.Name,
                report.Data,
                report.LaikotarpioPradžia,
                report.LaikotarpioPabaiga,
                Author = report.FkDarbuotojasidDarbuotojasNavigation.Vardas + " " +
                    report.FkDarbuotojasidDarbuotojasNavigation.Pavardė
            })
            .ToListAsync(cancellationToken);

        return reports
            .Select(report => new ReportListItemResponse(
                report.IdAtaskaita,
                report.Pavadinimas,
                report.Tipas,
                report.TypeName,
                DateOnly.FromDateTime(report.Data),
                ToDate(report.LaikotarpioPradžia),
                ToDate(report.LaikotarpioPabaiga),
                report.Author))
            .ToList();
    }

    // 6–7: Paprašyti / Grąžinti pasirinktos ataskaitos duomenis
    public async Task<ReportDetailsResponse?> GetDetailsAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var report = await db.Set<Ataskaita>()
            .AsNoTracking()
            .Where(item => item.IdAtaskaita == id)
            .Select(item => new
            {
                item.IdAtaskaita,
                item.Pavadinimas,
                item.Tipas,
                TypeName = item.TipasNavigation.Name,
                item.Data,
                item.LaikotarpioPradžia,
                item.LaikotarpioPabaiga,
                item.Turinys,
                Author = item.FkDarbuotojasidDarbuotojasNavigation.Vardas + " " +
                    item.FkDarbuotojasidDarbuotojasNavigation.Pavardė
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (report is null)
            return null;

        return new ReportDetailsResponse(
            report.IdAtaskaita,
            report.Pavadinimas,
            report.Tipas,
            report.TypeName,
            DateOnly.FromDateTime(report.Data),
            ToDate(report.LaikotarpioPradžia),
            ToDate(report.LaikotarpioPabaiga),
            report.Author,
            ReadContent(report.Turinys));
    }

    private static ReportContent? ReadContent(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        try
        {
            return JsonSerializer.Deserialize<ReportContent>(
                json,
                ReportGenerationService.JsonOptions);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static DateOnly? ToDate(DateTime? value) =>
        value is null ? null : DateOnly.FromDateTime(value.Value);
}
