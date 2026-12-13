using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RiedaLT.Api.Data;
using RiedaLT.Api.DTOs;
using RiedaLT.Api.Models;

namespace RiedaLT.Api.Services;

/// <summary>Report parameters after they passed validation.</summary>
public sealed record ReportParameters(
    int ReportType,
    DateOnly From,
    DateOnly To,
    int? CarId,
    int? BodyTypeId,
    bool CompareMonths
);

public enum ReportGenerationStatus
{
    Generated,
    NoData
}

public sealed record ReportGenerationResult(
    ReportGenerationStatus Status,
    ReportDetailsResponse? Report
);

/// <summary>
/// AKD control class "Ataskaitų generavimo valdiklis": validates the
/// parameters, selects reservation (Rezervacija) and payment (Mokėjimas)
/// data, lets "Ataskaitų skaičiavimo valdiklis" calculate the results and
/// saves the report (Ataskaita).
/// </summary>
public sealed class ReportGenerationService(
    RiedaLtContext db,
    ReportCalculationService calculator)
{
    public const int MaxMonths = 24;

    private const int CancelledReservationStatus = 4;

    public static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    private static readonly int[] SupportedReportTypes =
    [
        ReportCalculationService.OccupancyReport,
        ReportCalculationService.FinancialReport
    ];

    // 2: Pateikti ataskaitos generavimo formą
    public async Task<ReportGenerationFormResponse> GetFormAsync(
        CancellationToken cancellationToken)
    {
        var reportTypes = await db.Set<AtaskaitosTipas>()
            .AsNoTracking()
            .Where(type => SupportedReportTypes.Contains(type.IdAtaskaitosTipas))
            .OrderBy(type => type.IdAtaskaitosTipas)
            .Select(type => new ReportOption(type.IdAtaskaitosTipas, type.Name))
            .ToListAsync(cancellationToken);

        var cars = await db.Set<Automobilis>()
            .AsNoTracking()
            .OrderBy(car => car.Markė)
            .ThenBy(car => car.Modelis)
            .Select(car => new ReportCarOption(
                car.IdAutomobilis,
                car.Markė + " " + car.Modelis + " (" +
                    car.ValstybiniaiNumeriai + ")",
                car.KėbuloTipas))
            .ToListAsync(cancellationToken);

        var bodyTypes = await db.Set<KėbuloTipas>()
            .AsNoTracking()
            .OrderBy(type => type.Name)
            .Select(type => new ReportOption(type.IdKėbuloTipas, type.Name))
            .ToListAsync(cancellationToken);

        return new ReportGenerationFormResponse(reportTypes, cars, bodyTypes);
    }

    // 4: Tikrinti ataskaitos generavimo parametrus
    public async Task<(ReportParameters? Parameters, IReadOnlyList<string> Errors)>
        ValidateParametersAsync(
            GenerateReportRequest request,
            CancellationToken cancellationToken)
    {
        var errors = new List<string>();

        if (request.ReportType is not { } reportType ||
            !SupportedReportTypes.Contains(reportType))
        {
            errors.Add("Pasirinkite ataskaitos tipą.");
        }

        var from = ParseMonth(request.PeriodFrom);
        var to = ParseMonth(request.PeriodTo);

        if (from is null || to is null)
        {
            errors.Add("Pasirinkite laikotarpio pradžios ir pabaigos mėnesius.");
        }
        else
        {
            var currentMonth = new DateOnly(
                DateTime.Today.Year,
                DateTime.Today.Month,
                1);

            if (from > to)
                errors.Add("Laikotarpio pradžia negali būti vėlesnė už pabaigą.");

            if (to > currentMonth)
                errors.Add("Laikotarpis negali baigtis ateityje.");

            var monthCount =
                (to.Value.Year - from.Value.Year) * 12 +
                to.Value.Month - from.Value.Month + 1;

            if (monthCount > MaxMonths)
                errors.Add($"Laikotarpis negali viršyti {MaxMonths} mėnesių.");
        }

        if (request.CarId is { } carId &&
            !await db.Set<Automobilis>().AnyAsync(
                car => car.IdAutomobilis == carId,
                cancellationToken))
        {
            errors.Add("Pasirinktas automobilis nerastas.");
        }

        if (request.BodyTypeId is { } bodyTypeId &&
            !await db.Set<KėbuloTipas>().AnyAsync(
                type => type.IdKėbuloTipas == bodyTypeId,
                cancellationToken))
        {
            errors.Add("Pasirinktas kėbulo tipas nerastas.");
        }

        if (errors.Count > 0)
            return (null, errors);

        return (
            new ReportParameters(
                request.ReportType!.Value,
                from!.Value,
                to!.Value.AddMonths(1).AddDays(-1),
                request.CarId,
                request.BodyTypeId,
                request.CompareMonths),
            errors);
    }

    // 5–14
    public async Task<ReportGenerationResult> GenerateAsync(
        ReportParameters parameters,
        int administratorId,
        CancellationToken cancellationToken)
    {
        // opt [Pasirinkti papildomi filtrai] 5: Pritaikyti papildomus filtrus
        var cars = db.Set<Automobilis>().AsNoTracking();

        if (parameters.CarId is { } carId)
            cars = cars.Where(car => car.IdAutomobilis == carId);

        if (parameters.BodyTypeId is { } bodyTypeId)
            cars = cars.Where(car => car.KėbuloTipas == bodyTypeId);

        var carIds = await cars
            .Select(car => car.IdAutomobilis)
            .ToListAsync(cancellationToken);

        // 6: Atrinkti reikalingus rezervacijų ir mokėjimų duomenis
        var periodStart = parameters.From.ToDateTime(TimeOnly.MinValue);
        var periodEnd = parameters.To.ToDateTime(TimeOnly.MinValue);

        var reservations = new List<ReservationPeriod>();
        var payments = new List<PaymentRecord>();

        if (parameters.ReportType == ReportCalculationService.OccupancyReport)
        {
            reservations = (await db.Set<Rezervacija>()
                    .AsNoTracking()
                    .Where(item =>
                        carIds.Contains(item.FkAutomobilisidAutomobilis) &&
                        item.Būsena != CancelledReservationStatus &&
                        item.Pradžia <= periodEnd &&
                        item.Pabaiga >= periodStart)
                    .Select(item => new
                    {
                        item.FkAutomobilisidAutomobilis,
                        item.Pradžia,
                        item.Pabaiga
                    })
                    .ToListAsync(cancellationToken))
                .Select(item => new ReservationPeriod(
                    item.FkAutomobilisidAutomobilis,
                    DateOnly.FromDateTime(item.Pradžia),
                    DateOnly.FromDateTime(item.Pabaiga)))
                .ToList();
        }
        else
        {
            payments = (await db.Set<Mokėjimas>()
                    .AsNoTracking()
                    .Where(item =>
                        carIds.Contains(
                            item.FkRezervacijaidRezervacijaNavigation
                                .FkAutomobilisidAutomobilis) &&
                        item.Data >= periodStart &&
                        item.Data <= periodEnd)
                    .Select(item => new { item.Data, item.Suma })
                    .ToListAsync(cancellationToken))
                .Select(item => new PaymentRecord(
                    DateOnly.FromDateTime(item.Data),
                    item.Suma))
                .ToList();
        }

        var dataFound = parameters.ReportType ==
            ReportCalculationService.OccupancyReport
                ? reservations.Count > 0
                : payments.Count > 0;

        // alt [Duomenų nerasta] 15: Pranešti, kad duomenų nerasta
        if (!dataFound)
            return new ReportGenerationResult(ReportGenerationStatus.NoData, null);

        // 7: Suskirstyti duomenis pagal mėnesius
        var months = calculator.SplitIntoMonths(parameters.From, parameters.To);
        var results = new List<ReportMonthResult>();

        // loop [Kiekvienam mėnesio laikotarpiui]
        foreach (var month in months)
        {
            var monthKey = month.ToString("yyyy-MM", CultureInfo.InvariantCulture);

            if (parameters.ReportType == ReportCalculationService.OccupancyReport)
            {
                // 8–9
                var occupiedDays = calculator.CalculateOccupiedDays(
                    month,
                    reservations);

                results.Add(new ReportMonthResult
                {
                    Month = monthKey,
                    OccupiedDays = occupiedDays,
                    OccupancyPercent = calculator.CalculateOccupancyPercent(
                        month,
                        occupiedDays,
                        carIds.Count)
                });
            }
            else
            {
                // 10–11
                var (sum, count) = calculator.SumPayments(month, payments);

                results.Add(new ReportMonthResult
                {
                    Month = monthKey,
                    PaymentsSum = sum,
                    PaymentsCount = count,
                    AveragePayment = calculator.CalculateAveragePayment(sum, count)
                });
            }
        }

        // opt [Pasirinkta palyginimo opcija ir bent 2 mėnesiai]
        // 12: Nustatyti didžiausią pokytį
        var biggestChange = parameters.CompareMonths && results.Count >= 2
            ? calculator.FindBiggestChange(parameters.ReportType, results)
            : null;

        var content = new ReportContent
        {
            Filters = await BuildFiltersAsync(
                parameters,
                carIds.Count,
                cancellationToken),
            Months = results,
            BiggestChange = biggestChange
        };

        // 13: Išsaugoti sugeneruotą ataskaitą
        var typeName = await db.Set<AtaskaitosTipas>()
            .Where(type => type.IdAtaskaitosTipas == parameters.ReportType)
            .Select(type => type.Name)
            .SingleAsync(cancellationToken);

        var report = new Ataskaita
        {
            Pavadinimas = BuildTitle(typeName, parameters),
            Data = DateTime.Today,
            Tipas = parameters.ReportType,
            FkDarbuotojasidDarbuotojas = administratorId,
            LaikotarpioPradžia = periodStart,
            LaikotarpioPabaiga = periodEnd,
            Turinys = JsonSerializer.Serialize(content, JsonOptions)
        };

        db.Set<Ataskaita>().Add(report);
        await db.SaveChangesAsync(cancellationToken);

        var author = await db.Set<Darbuotojas>()
            .Where(employee => employee.IdDarbuotojas == administratorId)
            .Select(employee => employee.Vardas + " " + employee.Pavardė)
            .SingleAsync(cancellationToken);

        // 14: Pateikti sugeneruotą ataskaitą
        return new ReportGenerationResult(
            ReportGenerationStatus.Generated,
            new ReportDetailsResponse(
                report.IdAtaskaita,
                report.Pavadinimas,
                report.Tipas,
                typeName,
                DateOnly.FromDateTime(report.Data),
                parameters.From,
                parameters.To,
                author,
                content));
    }

    private async Task<ReportFilters> BuildFiltersAsync(
        ReportParameters parameters,
        int carCount,
        CancellationToken cancellationToken)
    {
        string? carName = null;
        string? bodyTypeName = null;

        if (parameters.CarId is { } carId)
        {
            carName = await db.Set<Automobilis>()
                .Where(car => car.IdAutomobilis == carId)
                .Select(car => car.Markė + " " + car.Modelis + " (" +
                    car.ValstybiniaiNumeriai + ")")
                .SingleAsync(cancellationToken);
        }

        if (parameters.BodyTypeId is { } bodyTypeId)
        {
            bodyTypeName = await db.Set<KėbuloTipas>()
                .Where(type => type.IdKėbuloTipas == bodyTypeId)
                .Select(type => type.Name)
                .SingleAsync(cancellationToken);
        }

        return new ReportFilters
        {
            CarId = parameters.CarId,
            CarName = carName,
            BodyTypeId = parameters.BodyTypeId,
            BodyTypeName = bodyTypeName,
            CompareMonths = parameters.CompareMonths,
            CarCount = carCount
        };
    }

    private static string BuildTitle(string typeName, ReportParameters parameters)
    {
        var from = parameters.From.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        var to = parameters.To.ToString("yyyy-MM", CultureInfo.InvariantCulture);
        var period = from == to ? from : $"{from} – {to}";

        return $"{typeName} ataskaita {period}";
    }

    private static DateOnly? ParseMonth(string? value) =>
        DateOnly.TryParseExact(
            $"{value?.Trim()}-01",
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var month)
            ? month
            : null;
}
