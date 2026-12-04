using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RiedaLT.Api.Data;
using RiedaLT.Api.DTOs;
using RiedaLT.Api.Models;

namespace RiedaLT.Api.Controllers;

[ApiController]
[Route("api/cars")]
public class CarsController(RiedaLtContext db) : ControllerBase
{
    private static readonly Expression<Func<Automobilis, CarResponse>> CarProjection =
        car => new CarResponse(
            car.IdAutomobilis,
            car.Markė,
            car.Modelis,
            car.Metai,
            car.Rida,
            car.ParosKaina,
            car.VietųSkaičius,
            car.BagažinėsLitražas,
            car.KuroSuvartojimas,
            car.KuroTipasNavigation.Name,
            car.PavarųDėžėNavigation.Name,
            car.KėbuloTipasNavigation.Name
        );

    private IQueryable<Automobilis> ReservableCars() =>
        db.Set<Automobilis>()
            .AsNoTracking()
            .Where(car => car.Būsena == 1 || car.Būsena == 2);

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CarResponse>>> GetAll(
        CancellationToken cancellationToken
    )
    {
        var cars = await ReservableCars()
            .OrderBy(car => car.Markė)
            .ThenBy(car => car.Modelis)
            .Select(CarProjection)
            .ToListAsync(cancellationToken);

        return Ok(cars);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CarResponse>> GetById(
        int id,
        CancellationToken cancellationToken
    )
    {
        var car = await ReservableCars()
            .Where(car => car.IdAutomobilis == id)
            .Select(CarProjection)
            .FirstOrDefaultAsync(cancellationToken);

        return car is null
            ? NotFound(new { message = "Automobilis nerastas." })
            : Ok(car);
    }
}
