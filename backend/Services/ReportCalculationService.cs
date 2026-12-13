using RiedaLT.Api.DTOs;

namespace RiedaLT.Api.Services;

/// <summary>Reservation period used for occupancy calculations.</summary>
public sealed record ReservationPeriod(int CarId, DateOnly Start, DateOnly End);

/// <summary>Payment used for financial calculations.</summary>
public sealed record PaymentRecord(DateOnly Date, decimal Amount);

/// <summary>
/// AKD control class "Ataskaitų skaičiavimo valdiklis": all calculations for
/// a generated report. It does not access the database; the report generation
/// controller passes the selected reservation and payment data to it.
/// </summary>
public sealed class ReportCalculationService
{
    public const int OccupancyReport = 1;
    public const int FinancialReport = 2;

    // 7: Suskirstyti duomenis pagal mėnesius
    public IReadOnlyList<DateOnly> SplitIntoMonths(DateOnly from, DateOnly to)
    {
        var months = new List<DateOnly>();
        var month = new DateOnly(from.Year, from.Month, 1);

        while (month <= to)
        {
            months.Add(month);
            month = month.AddMonths(1);
        }

        return months;
    }

    // 8: Apskaičiuoti užimtas nuomos dienas
    // A rental occupies the car from its start day up to (not including) its
    // end day, the same way rental days are counted for the price.
    public int CalculateOccupiedDays(
        DateOnly month,
        IEnumerable<ReservationPeriod> reservations)
    {
        var monthStart = month;
        var nextMonthStart = month.AddMonths(1);

        return reservations.Sum(reservation =>
        {
            var end = reservation.End > reservation.Start
                ? reservation.End
                : reservation.Start.AddDays(1);

            var overlapStart = reservation.Start > monthStart
                ? reservation.Start
                : monthStart;
            var overlapEnd = end < nextMonthStart ? end : nextMonthStart;

            return Math.Max(0, overlapEnd.DayNumber - overlapStart.DayNumber);
        });
    }

    // 9: Apskaičiuoti užimtumo procentą
    public decimal CalculateOccupancyPercent(
        DateOnly month,
        int occupiedDays,
        int carCount)
    {
        var availableDays =
            carCount * DateTime.DaysInMonth(month.Year, month.Month);

        if (availableDays == 0)
            return 0;

        var percent = occupiedDays * 100m / availableDays;
        return Math.Round(Math.Min(percent, 100m), 2);
    }

    // 10: Susumuoti apmokėtų mokėjimų sumas
    public (decimal Sum, int Count) SumPayments(
        DateOnly month,
        IEnumerable<PaymentRecord> payments)
    {
        var monthPayments = payments
            .Where(payment =>
                payment.Date.Year == month.Year &&
                payment.Date.Month == month.Month)
            .ToList();

        return (
            Math.Round(monthPayments.Sum(payment => payment.Amount), 2),
            monthPayments.Count);
    }

    // 11: Apskaičiuoti vidutinį mokėjimą
    public decimal CalculateAveragePayment(decimal sum, int count) =>
        count == 0 ? 0 : Math.Round(sum / count, 2);

    // 12: Nustatyti didžiausią pokytį
    public ReportBiggestChange? FindBiggestChange(
        int reportType,
        IReadOnlyList<ReportMonthResult> months)
    {
        if (months.Count < 2)
            return null;

        var metric = reportType == OccupancyReport
            ? "Užimtumo procentas"
            : "Apmokėtų mokėjimų suma";

        decimal Value(ReportMonthResult result) =>
            reportType == OccupancyReport
                ? result.OccupancyPercent ?? 0
                : result.PaymentsSum ?? 0;

        ReportBiggestChange? biggest = null;

        for (var index = 1; index < months.Count; index++)
        {
            var fromValue = Value(months[index - 1]);
            var toValue = Value(months[index]);
            var change = toValue - fromValue;

            if (biggest is not null &&
                Math.Abs(change) <= Math.Abs(biggest.Change))
            {
                continue;
            }

            biggest = new ReportBiggestChange(
                months[index - 1].Month,
                months[index].Month,
                metric,
                fromValue,
                toValue,
                Math.Round(change, 2),
                fromValue == 0
                    ? null
                    : Math.Round(change * 100m / fromValue, 2));
        }

        return biggest;
    }
}
