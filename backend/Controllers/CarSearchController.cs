using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RiedaLT.Api.Data;
using RiedaLT.Api.DTOs;
using RiedaLT.Api.Models;

namespace RiedaLT.Api.Controllers;

[ApiController]
[Route("api/cars")]
public class CarSearchController(
    RiedaLtContext db,
    IWebHostEnvironment environment
) : ControllerBase
{
    private IQueryable<Automobilis> ReservableCars() =>
        db.Set<Automobilis>()
            .AsNoTracking()
            .Include(car => car.KuroTipasNavigation)
            .Include(car => car.PavarųDėžėNavigation)
            .Include(car => car.KėbuloTipasNavigation)
            .Where(car => car.Būsena == 1 || car.Būsena == 2);

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CarResponse>>> GetAll(
        CancellationToken cancellationToken
    )
    {
        var cars = await ReservableCars()
            .OrderBy(car => car.Markė)
            .ThenBy(car => car.Modelis)
            .ToListAsync(cancellationToken);

        return Ok(cars.Select(Map).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CarResponse>> GetById(
        int id,
        CancellationToken cancellationToken
    )
    {
        var car = await ReservableCars()
            .Where(car => car.IdAutomobilis == id)
            .FirstOrDefaultAsync(cancellationToken);

        return car is null
            ? NotFound(new { message = "Automobilis nerastas." })
            : Ok(Map(car));
    }

    [HttpGet("{id:int}/photo")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetPhoto(int id)
    {
        var photoDirectory = GetPhotoDirectory();
        var filePath = Directory.Exists(photoDirectory)
            ? Directory.EnumerateFiles(
                    photoDirectory,
                    $"{id}.*",
                    SearchOption.TopDirectoryOnly)
                .FirstOrDefault()
            : null;

        if (filePath is null)
            return NotFound();

        var provider =
            new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
        if (!provider.TryGetContentType(filePath, out var contentType))
            contentType = "application/octet-stream";

        return PhysicalFile(filePath, contentType);
    }

    private CarResponse Map(Automobilis car) =>
        new(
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
            car.KėbuloTipasNavigation.Name,
            GetPhotoUrl(car.IdAutomobilis)
        );

    private string? GetPhotoUrl(int id)
    {
        var photoDirectory = GetPhotoDirectory();

        return Directory.Exists(photoDirectory) &&
            Directory.EnumerateFiles(
                    photoDirectory,
                    $"{id}.*",
                    SearchOption.TopDirectoryOnly)
                .Any()
            ? $"/api/cars/{id}/photo"
            : null;
    }

    private string GetPhotoDirectory()
    {
        var webRootPath = environment.WebRootPath ??
            Path.Combine(environment.ContentRootPath, "wwwroot");
        return Path.Combine(webRootPath, "car-images");
    }
}
