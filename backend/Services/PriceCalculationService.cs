using Microsoft.EntityFrameworkCore;
using RiedaLT.Api.Data;
using RiedaLT.Api.DTOs;
using RiedaLT.Api.Models;

namespace RiedaLT.Api.Services;

public class PriceCalculationService
{
    private readonly RiedaLtContext _db;

    public PriceCalculationService(RiedaLtContext db)
    {
        _db = db;
    }

    private static readonly HashSet<(int Month, int Day)> Holidays = new()
    {
        (1, 1),
        (2, 16),
        (3, 11),
        (5, 1),
        (6, 24),
        (7, 6),
        (8, 15),
        (11, 1),
        (11, 2),
        (12, 24),
        (12, 25),
        (12, 26)
    };

    private static decimal GetCoefficient(DateOnly date)
    {
        decimal coefficient = 1m;

        if (date.Month is 6 or 7 or 8)
        {
            coefficient *= 1.20m;
        }
        else if (date.Month is 12 or 1 or 2)
        {
            coefficient *= 1.10m;
        }

        if (Holidays.Contains((date.Month, date.Day)))
        {
            coefficient *= 1.25m;
        }

        return coefficient;
    }

    private static decimal RoundPrice(decimal price)
    {
        return Math.Round(
            price,
            2,
            MidpointRounding.AwayFromZero
        );
    }

    public async Task<PriceCalculationResponse> CalculateAsync(
        PriceCalculationRequest request)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        if (request.StartDate < today)
        {
            throw new ArgumentException(
                "Nuomos pradžia negali būti praeityje."
            );
        }

        if (request.EndDate <= request.StartDate)
        {
            throw new ArgumentException(
                "Nuomos pabaiga turi būti vėlesnė už pradžią."
            );
        }

        int rentalDays =
            request.EndDate.DayNumber -
            request.StartDate.DayNumber;

        if (rentalDays > 365)
        {
            throw new ArgumentException(
                "Nuomos laikotarpis negali viršyti 365 dienų."
            );
        }

        var car = await _db.Set<Automobilis>()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                a => a.IdAutomobilis == request.CarId
            );

        if (car == null)
        {
            throw new KeyNotFoundException(
                "Automobilis nerastas."
            );
        }

        if (car.ParosKaina < 0)
        {
            throw new ArgumentException(
                "Neteisinga automobilio paros kaina."
            );
        }

        var result = new PriceCalculationResponse
        {
            RentalDays = rentalDays,
            BaseDailyPrice = car.ParosKaina,
            BasePrice = RoundPrice(
                rentalDays * car.ParosKaina
            )
        };

        for (int i = 0; i < rentalDays; i++)
        {
            var date = request.StartDate.AddDays(i);

            decimal coefficient = GetCoefficient(date);

            decimal dailyPrice = RoundPrice(
                car.ParosKaina * coefficient
            );

            result.DailyPrices.Add(
                new DailyPriceResponse
                {
                    Date = date,
                    Coefficient = coefficient,
                    Price = dailyPrice
                }
            );

            result.RentalPrice += dailyPrice;
        }

        result.TariffAdjustment =
            result.RentalPrice - result.BasePrice;

        var selectedServices = request.Services
            ?? new List<SelectedServiceRequest>();

        if (selectedServices
            .GroupBy(s => s.ServiceId)
            .Any(g => g.Count() > 1))
        {
            throw new ArgumentException(
                "Paslaugos negali kartotis."
            );
        }

        var serviceIds = selectedServices
            .Select(s => s.ServiceId)
            .ToList();

        var services = await _db.Set<Paslauga>()
            .AsNoTracking()
            .Where(s => serviceIds.Contains(s.IdPaslauga))
            .ToDictionaryAsync(s => s.IdPaslauga);

        foreach (var selected in selectedServices)
        {
            if (!services.TryGetValue(
                selected.ServiceId,
                out var service))
            {
                throw new KeyNotFoundException(
                    "Pasirinkta paslauga nerasta."
                );
            }

            var rule = AdditionalServiceRules.GetRule(
                service.Pavadinimas
            );

            if (selected.Quantity < 1 ||
                selected.Quantity > rule.MaxQuantity)
            {
                throw new ArgumentException(
                    $"Paslaugos „{service.Pavadinimas}“ " +
                    $"leistinas kiekis: nuo 1 iki {rule.MaxQuantity}."
                );
            }

            if (service.Kaina < 0)
            {
                throw new ArgumentException(
                    "Neteisinga paslaugos kaina."
                );
            }

            decimal serviceTotal = RoundPrice(
                service.Kaina *
                selected.Quantity *
                rentalDays
            );

            result.Services.Add(
                new ServicePriceResponse
                {
                    ServiceId = service.IdPaslauga,
                    Name = service.Pavadinimas,
                    Quantity = selected.Quantity,
                    UnitPrice = service.Kaina,
                    TotalPrice = serviceTotal
                }
            );

            result.ServicesPrice += serviceTotal;
        }

        result.TotalPrice = RoundPrice(
            result.RentalPrice + result.ServicesPrice
        );

        return result;
    }
}