using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RiedaLT.Api.Data;
using RiedaLT.Api.DTOs;
using RiedaLT.Api.Models;
using RiedaLT.Api.Services;

namespace RiedaLT.Api.Controllers;

[ApiController]
[Route("api/cars")]
public class CarsController(
    RiedaLtContext db,
    ICarManagementService carManagement,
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
        var webRootPath = environment.WebRootPath ??
            Path.Combine(environment.ContentRootPath, "wwwroot");
        var photoDirectory = Path.Combine(webRootPath, "car-images");

        return Directory.Exists(photoDirectory) &&
            Directory.EnumerateFiles(
                    photoDirectory,
                    $"{id}.*",
                    SearchOption.TopDirectoryOnly)
                .Any()
            ? $"/api/cars/{id}/photo"
            : null;
    }

    [AllowAnonymous]
    [HttpGet("{id:int}/photo")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetPhoto(int id)
    {
        var webRootPath = environment.WebRootPath ??
            Path.Combine(environment.ContentRootPath, "wwwroot");
        var photoDirectory = Path.Combine(webRootPath, "car-images");

        var filePath = Directory.Exists(photoDirectory)
            ? Directory.EnumerateFiles(
                    photoDirectory,
                    $"{id}.*",
                    SearchOption.TopDirectoryOnly)
                .FirstOrDefault()
            : null;

        if (filePath is null)
            return NotFound();

        var provider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
        if (!provider.TryGetContentType(filePath, out var contentType))
            contentType = "application/octet-stream";

        return PhysicalFile(filePath, contentType);
    }

    /// <summary>Returns all cars for the employee management screen.</summary>
    [Authorize(Roles = "employee")]
    [HttpGet("management")]
    [ProducesResponseType<IReadOnlyList<CarManagementResponse>>(
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CarManagementResponse>>>
        GetManagementList(CancellationToken cancellationToken)
    {
        return Ok(await carManagement.GetAllAsync(cancellationToken));
    }

    /// <summary>Returns one car for the employee management screen.</summary>
    [Authorize(Roles = "employee")]
    [HttpGet("management/{id:int}")]
    [ProducesResponseType<CarManagementResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CarManagementResponse>> GetManagementById(
        int id,
        CancellationToken cancellationToken)
    {
        var car = await carManagement.GetByIdAsync(id, cancellationToken);
        return car is null
            ? NotFound(new { message = "Automobilis nerastas." })
            : Ok(car);
    }

    /// <summary>Adds a car to the fleet.</summary>
    [Authorize(Roles = "employee")]
    [HttpPost]
    [ProducesResponseType<CarManagementResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CarManagementResponse>> Create(
        CreateCarRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var car = await carManagement.CreateAsync(
                request,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetManagementById),
                new { id = car.Id },
                car);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }

    /// <summary>Updates an existing fleet car.</summary>
    [Authorize(Roles = "employee")]
    [HttpPut("{id:int}")]
    [ProducesResponseType<CarManagementResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CarManagementResponse>> Update(
        int id,
        UpdateCarRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var car = await carManagement.UpdateAsync(
                id,
                request,
                cancellationToken);

            return car is null
                ? NotFound(new { message = "Automobilis nerastas." })
                : Ok(car);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }

    /// <summary>Uploads or replaces a car photo.</summary>
    [Authorize(Roles = "employee")]
    [HttpPost("management/{id:int}/photo")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    [ProducesResponseType<CarManagementResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CarManagementResponse>> UploadPhoto(
        int id,
        [FromForm] IFormFile photo,
        CancellationToken cancellationToken)
    {
        try
        {
            var car = await carManagement.UploadPhotoAsync(
                id,
                photo,
                cancellationToken);

            return car is null
                ? NotFound(new { message = "Automobilis nerastas." })
                : Ok(car);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    /// <summary>Deletes a car that has no reservation history.</summary>
    [Authorize(Roles = "employee")]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await carManagement.DeleteAsync(id, cancellationToken);
        return result switch
        {
            CarDeleteResult.Deleted => NoContent(),
            CarDeleteResult.NotFound =>
                NotFound(new { message = "Automobilis nerastas." }),
            _ => Conflict(new
            {
                message =
                    "Automobilio pašalinti negalima, nes jis turi rezervacijų istoriją."
            })
        };
    }
}
