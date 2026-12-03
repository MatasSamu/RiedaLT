using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RiedaLT.Api.Data;
using RiedaLT.Api.DTOs;
using RiedaLT.Api.Models;
using RiedaLT.Api.Services;

namespace RiedaLT.Api.Controllers;

[ApiController]
[Authorize(Roles = "customer")]
[Route("api/reservations")]
public class ReservationsController(
    RiedaLtContext db,
    PriceCalculationService pricing
) : ControllerBase
{
    private int ClientId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private static readonly string[] Cities =
        ["Kaunas", "Vilnius", "Klaipėda"];

    private IQueryable<Rezervacija> Mine() =>
        db.Set<Rezervacija>()
            .Where(r => r.FkKlientasidKlientas == ClientId);

    private IQueryable<Rezervacija> Details(
        IQueryable<Rezervacija> query
    ) => query
        .Include(r => r.BūsenaNavigation)
        .Include(r => r.FkAutomobilisidAutomobilisNavigation)
        .Include(r => r.RezervacijosPaslauga)
        .ThenInclude(s => s.FkPaslaugaidPaslaugaNavigation);

    private static object Map(Rezervacija r) => new
    {
        id = r.IdRezervacija,
        number = r.RezervacijosNr,
        carId = r.FkAutomobilisidAutomobilis,

        carName =
            r.FkAutomobilisidAutomobilisNavigation.Markė +
            " " +
            r.FkAutomobilisidAutomobilisNavigation.Modelis,

        startDate = r.Pradžia.ToString("yyyy-MM-dd"),
        endDate = r.Pabaiga.ToString("yyyy-MM-dd"),

        pickupLocation = r.PaėmimoVieta,
        returnLocation = r.GrąžinimoVieta,

        totalPrice = r.BendraKaina,
        status = r.BūsenaNavigation.Name,
        statusId = r.Būsena,

        services = r.RezervacijosPaslauga.Select(s => new
        {
            serviceId = s.FkPaslaugaidPaslauga,
            name = s.FkPaslaugaidPaslaugaNavigation.Pavadinimas,
            quantity = s.Kiekis,
            totalPrice = s.Kaina
        })
    };

    private Task<bool> Overlaps(
        int carId,
        DateTime start,
        DateTime end,
        int? excludeId = null
    ) => db.Set<Rezervacija>().AnyAsync(r =>
        (excludeId == null || r.IdRezervacija != excludeId) &&
        r.FkAutomobilisidAutomobilis == carId &&
        (r.Būsena == 1 || r.Būsena == 2 || r.Būsena == 5) &&
        r.Pradžia < end &&
        r.Pabaiga > start
    );

    [HttpGet]
    public async Task<IActionResult> List() =>
        Ok(
            (
                await Details(Mine())
                    .AsNoTracking()
                    .OrderByDescending(r => r.IdRezervacija)
                    .ToListAsync()
            ).Select(Map)
        );

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var r = await Details(Mine())
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.IdRezervacija == id);

        return r == null
            ? NotFound(new { message = "Rezervacija nerasta." })
            : Ok(Map(r));
    }

    [HttpGet("availability")]
    public async Task<IActionResult> Availability(
        int carId,
        DateOnly startDate,
        DateOnly endDate,
        int? reservationId = null
    )
    {
        if (
            startDate < DateOnly.FromDateTime(DateTime.Today) ||
            endDate <= startDate
        )
        {
            return BadRequest(new
            {
                message = "Neteisingos datos."
            });
        }

        if (
            reservationId.HasValue &&
            !await Mine().AnyAsync(r =>
                r.IdRezervacija == reservationId &&
                r.FkAutomobilisidAutomobilis == carId)
        )
        {
            return NotFound();
        }

        var car = await db.Set<Automobilis>()
            .FindAsync(carId);

        if (car == null)
        {
            return NotFound(new
            {
                message = "Automobilis nerastas."
            });
        }

        return Ok(new
        {
            available =
                car.Būsena is 1 or 2 &&
                !await Overlaps(
                    carId,
                    startDate.ToDateTime(TimeOnly.MinValue),
                    endDate.ToDateTime(TimeOnly.MinValue),
                    reservationId
                )
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateReservationRequest request
    )
    {
        if (
            !Cities.Contains(request.PickupLocation) ||
            !Cities.Contains(request.ReturnLocation)
        )
        {
            return BadRequest(new
            {
                message = "Pasirinkite paėmimo ir grąžinimo vietas."
            });
        }

        await using var tx =
            await db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable
            );

        try
        {
            var price = await pricing.CalculateAsync(request);

            if (price.TotalPrice != request.ExpectedTotalPrice)
            {
                return Conflict(new
                {
                    message = "Kaina pasikeitė. Perskaičiuokite kainą."
                });
            }

            var start =
                request.StartDate.ToDateTime(TimeOnly.MinValue);

            var end =
                request.EndDate.ToDateTime(TimeOnly.MinValue);

            var car = await db.Set<Automobilis>()
                .FindAsync(request.CarId);

            if (
                car == null ||
                car.Būsena is not (1 or 2) ||
                await Overlaps(request.CarId, start, end)
            )
            {
                return Conflict(new
                {
                    message = "Automobilis nepasiekiamas pasirinktomis datomis."
                });
            }

            var employee = await db.Set<Darbuotojas>()
                .Where(e => e.Pareigos == 1)
                .OrderBy(e => e.IdDarbuotojas)
                .FirstOrDefaultAsync();

            if (employee == null)
            {
                return Conflict(new
                {
                    message = "Nėra darbuotojo rezervacijai priskirti."
                });
            }

            var reservation = new Rezervacija
            {
                Pradžia = start,
                Pabaiga = end,
                BendraKaina = price.TotalPrice,

                RezervacijosNr =
                    "RLT-" +
                    Guid.NewGuid().ToString("N").ToUpperInvariant(),

                PaėmimoVieta = request.PickupLocation,
                GrąžinimoVieta = request.ReturnLocation,

                Būsena = 5,

                FkKlientasidKlientas = ClientId,

                FkDarbuotojasidDarbuotojas =
                    employee.IdDarbuotojas,

                FkAutomobilisidAutomobilis =
                    request.CarId
            };

            foreach (var s in price.Services)
            {
                reservation.RezervacijosPaslauga.Add(
                    new RezervacijosPaslauga
                    {
                        FkPaslaugaidPaslauga = s.ServiceId,
                        Kiekis = s.Quantity,
                        Kaina = s.TotalPrice
                    }
                );
            }

            db.Add(reservation);

            await db.SaveChangesAsync();
            await tx.CommitAsync();

            return CreatedAtAction(
                nameof(Get),
                new { id = reservation.IdRezervacija },
                new
                {
                    id = reservation.IdRezervacija,
                    number = reservation.RezervacijosNr
                }
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (DbUpdateException)
        {
            return Conflict(new
            {
                message = "Rezervacijos išsaugoti nepavyko. Bandykite dar kartą."
            });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Edit(
        int id,
        CreateReservationRequest request
    )
    {
        if (
            !Cities.Contains(request.PickupLocation) ||
            !Cities.Contains(request.ReturnLocation)
        )
        {
            return BadRequest(new
            {
                message = "Neteisingos vietos."
            });
        }

        await using var tx =
            await db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable
            );

        try
        {
            var r = await Mine()
                .Include(x => x.RezervacijosPaslauga)
                .FirstOrDefaultAsync(x =>
                    x.IdRezervacija == id);

            if (r == null)
            {
                return NotFound(new
                {
                    message = "Rezervacija nerasta."
                });
            }

            if (
                r.Būsena != 5 ||
                r.Pradžia < DateTime.Today
            )
            {
                return Conflict(new
                {
                    message = "Rezervacijos redaguoti negalima."
                });
            }

            if (request.CarId != r.FkAutomobilisidAutomobilis)
            {
                return BadRequest(new
                {
                    message = "Automobilio keisti negalima."
                });
            }

            var price = await pricing.CalculateAsync(request);

            if (price.TotalPrice != request.ExpectedTotalPrice)
            {
                return Conflict(new
                {
                    message = "Kaina pasikeitė. Perskaičiuokite kainą."
                });
            }

            var start =
                request.StartDate.ToDateTime(TimeOnly.MinValue);

            var end =
                request.EndDate.ToDateTime(TimeOnly.MinValue);

            var car = await db.Set<Automobilis>()
                .FindAsync(request.CarId);

            if (
                car == null ||
                car.Būsena is not (1 or 2) ||
                await Overlaps(
                    request.CarId,
                    start,
                    end,
                    id
                )
            )
            {
                return Conflict(new
                {
                    message = "Automobilis pasirinktomis datomis nepasiekiamas."
                });
            }

            db.RemoveRange(
                r.RezervacijosPaslauga.ToList()
            );

            r.RezervacijosPaslauga.Clear();

            foreach (var service in price.Services)
            {
                r.RezervacijosPaslauga.Add(
                    new RezervacijosPaslauga
                    {
                        FkPaslaugaidPaslauga =
                            service.ServiceId,

                        Kiekis = service.Quantity,
                        Kaina = service.TotalPrice
                    }
                );
            }

            r.Pradžia = start;
            r.Pabaiga = end;
            r.BendraKaina = price.TotalPrice;

            r.PaėmimoVieta = request.PickupLocation;
            r.GrąžinimoVieta = request.ReturnLocation;

            await db.SaveChangesAsync();
            await tx.CommitAsync();

            return Ok(new
            {
                id,
                message = "Rezervacija atnaujinta."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (DbUpdateException)
        {
            return Conflict(new
            {
                message = "Pakeitimų išsaugoti nepavyko."
            });
        }
    }

    [HttpPost("{id:int}/cancel-pending")]
    public async Task<IActionResult> CancelPending(int id)
    {
        var r = await Mine()
            .FirstOrDefaultAsync(r =>
                r.IdRezervacija == id);

        if (r == null)
        {
            return NotFound();
        }

        var count = await Mine()
            .Where(x =>
                x.IdRezervacija == id &&
                x.Būsena == 5)
            .ExecuteUpdateAsync(s =>
                s.SetProperty(x => x.Būsena, 4)
            );

        return count == 1
            ? Ok(new
            {
                message = "Rezervacija atšaukta."
            })
            : Conflict(new
            {
                message = "Atšaukti galima tik neapmokėtą rezervaciją."
            });
    }
}