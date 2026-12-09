using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using RiedaLT.Api.Data;
using RiedaLT.Api.DTOs;
using RiedaLT.Api.Models;

namespace RiedaLT.Api.Services;

public sealed class CarManagementService(
    RiedaLtContext db,
    IWebHostEnvironment environment)
    : ICarManagementService
{
    private const long MaxPhotoSize = 5 * 1024 * 1024;

    public async Task<IReadOnlyList<CarManagementResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var cars = await db.Set<Automobilis>()
            .AsNoTracking()
            .Include(car => car.BūsenaNavigation)
            .Include(car => car.KuroTipasNavigation)
            .Include(car => car.PavarųDėžėNavigation)
            .Include(car => car.KėbuloTipasNavigation)
            .OrderBy(car => car.Markė)
            .ThenBy(car => car.Modelis)
            .ToListAsync(cancellationToken);

        return cars.Select(Map).ToList();
    }

    public async Task<CarManagementResponse?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var car = await db.Set<Automobilis>()
            .AsNoTracking()
            .Include(item => item.BūsenaNavigation)
            .Include(item => item.KuroTipasNavigation)
            .Include(item => item.PavarųDėžėNavigation)
            .Include(item => item.KėbuloTipasNavigation)
            .FirstOrDefaultAsync(
                item => item.IdAutomobilis == id,
                cancellationToken);

        return car is null ? null : Map(car);
    }

    public async Task<CarManagementResponse> CreateAsync(
        CreateCarRequest request,
        CancellationToken cancellationToken)
    {
        await EnsureUniqueIdentifiersAsync(
            request.LicensePlate,
            request.VinCode,
            null,
            cancellationToken);

        var references = await ResolveReferencesAsync(
            request.Status,
            request.FuelType,
            request.Gearbox,
            request.VehicleType,
            cancellationToken);

        var car = new Automobilis();
        Apply(car, request, references);
        db.Set<Automobilis>().Add(car);
        await db.SaveChangesAsync(cancellationToken);

        return Map(car);
    }

    public async Task<CarManagementResponse?> UpdateAsync(
        int id,
        UpdateCarRequest request,
        CancellationToken cancellationToken)
    {
        var car = await db.Set<Automobilis>()
            .Include(item => item.BūsenaNavigation)
            .Include(item => item.KuroTipasNavigation)
            .Include(item => item.PavarųDėžėNavigation)
            .Include(item => item.KėbuloTipasNavigation)
            .FirstOrDefaultAsync(
                item => item.IdAutomobilis == id,
                cancellationToken);

        if (car is null)
            return null;

        await EnsureUniqueIdentifiersAsync(
            request.LicensePlate,
            request.VinCode,
            id,
            cancellationToken);

        var references = await ResolveReferencesAsync(
            request.Status,
            request.FuelType,
            request.Gearbox,
            request.VehicleType,
            cancellationToken);

        Apply(car, request, references);
        await db.SaveChangesAsync(cancellationToken);

        return Map(car);
    }

    public async Task<CarManagementResponse?> UploadPhotoAsync(
        int id,
        IFormFile photo,
        CancellationToken cancellationToken)
    {
        if (photo is null || photo.Length == 0)
        {
            throw new ArgumentException("Pasirinkite nuotraukos failą.");
        }

        if (photo.Length > MaxPhotoSize)
        {
            throw new ArgumentException(
                "Nuotrauka negali būti didesnė nei 5 MB.");
        }

        await using var memory = new MemoryStream();
        await photo.CopyToAsync(memory, cancellationToken);

        if (memory.Length > MaxPhotoSize)
        {
            throw new ArgumentException(
                "Nuotrauka negali būti didesnė nei 5 MB.");
        }

        var imageBytes = memory.ToArray();
        var extension = GetImageExtension(imageBytes);
        if (extension is null)
        {
            throw new ArgumentException(
                "Įkelkite JPEG, PNG arba WEBP formato nuotrauką.");
        }

        var car = await db.Set<Automobilis>()
            .Include(item => item.BūsenaNavigation)
            .Include(item => item.KuroTipasNavigation)
            .Include(item => item.PavarųDėžėNavigation)
            .Include(item => item.KėbuloTipasNavigation)
            .FirstOrDefaultAsync(
                item => item.IdAutomobilis == id,
                cancellationToken);

        if (car is null)
            return null;

        var photoDirectory = GetPhotoDirectory();
        Directory.CreateDirectory(photoDirectory);

        DeletePhotoFiles(id);

        var fileName = $"{id}{extension}";
        var filePath = Path.Combine(photoDirectory, fileName);
        await File.WriteAllBytesAsync(
            filePath,
            imageBytes,
            cancellationToken);

        return Map(car);
    }

    public async Task<CarDeleteResult> DeleteAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var car = await db.Set<Automobilis>()
            .FirstOrDefaultAsync(
                item => item.IdAutomobilis == id,
                cancellationToken);

        if (car is null)
            return CarDeleteResult.NotFound;

        if (await db.Set<Rezervacija>().AnyAsync(
                reservation =>
                    reservation.FkAutomobilisidAutomobilis == id,
                cancellationToken))
        {
            return CarDeleteResult.HasReservations;
        }

        db.Set<Automobilis>().Remove(car);
        await db.SaveChangesAsync(cancellationToken);

        DeletePhotoFiles(id);
        return CarDeleteResult.Deleted;
    }

    private string GetPhotoDirectory()
    {
        var webRootPath = environment.WebRootPath ??
            Path.Combine(environment.ContentRootPath, "wwwroot");
        return Path.Combine(webRootPath, "car-images");
    }

    private void DeletePhotoFiles(int id)
    {
        var photoDirectory = GetPhotoDirectory();
        if (!Directory.Exists(photoDirectory))
            return;

        foreach (var filePath in Directory.EnumerateFiles(
                     photoDirectory,
                     $"{id}.*",
                     SearchOption.TopDirectoryOnly))
        {
            File.Delete(filePath);
        }
    }

    private static string? GetImageExtension(byte[] bytes)
    {
        if (bytes.Length >= 3 &&
            bytes[0] == 0xFF &&
            bytes[1] == 0xD8 &&
            bytes[2] == 0xFF)
        {
            return ".jpg";
        }

        if (bytes.Length >= 8 &&
            bytes[0] == 0x89 &&
            bytes[1] == 0x50 &&
            bytes[2] == 0x4E &&
            bytes[3] == 0x47 &&
            bytes[4] == 0x0D &&
            bytes[5] == 0x0A &&
            bytes[6] == 0x1A &&
            bytes[7] == 0x0A)
        {
            return ".png";
        }

        if (bytes.Length >= 12 &&
            bytes[0] == (byte)'R' &&
            bytes[1] == (byte)'I' &&
            bytes[2] == (byte)'F' &&
            bytes[3] == (byte)'F' &&
            bytes[8] == (byte)'W' &&
            bytes[9] == (byte)'E' &&
            bytes[10] == (byte)'B' &&
            bytes[11] == (byte)'P')
        {
            return ".webp";
        }

        return null;
    }

    private async Task EnsureUniqueIdentifiersAsync(
        string licensePlate,
        string vinCode,
        int? excludedCarId,
        CancellationToken cancellationToken)
    {
        IQueryable<Automobilis> cars = db.Set<Automobilis>();
        if (excludedCarId.HasValue)
        {
            cars = cars.Where(car =>
                car.IdAutomobilis != excludedCarId.Value);
        }

        var duplicate = await cars.AnyAsync(
            car =>
                (car.ValstybiniaiNumeriai == licensePlate.Trim() ||
                 car.VinKodas == vinCode.Trim()),
            cancellationToken);

        if (duplicate)
        {
            throw new InvalidOperationException(
                "Valstybinis numeris arba VIN kodas jau priskirtas kitam automobiliui.");
        }
    }

    private async Task<CarReferences> ResolveReferencesAsync(
        string statusName,
        string fuelTypeName,
        string gearboxName,
        string vehicleTypeName,
        CancellationToken cancellationToken)
    {
        var status = await db.Set<AutomobilioBūsena>()
            .FirstOrDefaultAsync(
                item => item.Name == statusName.Trim(),
                cancellationToken);
        var fuelType = await db.Set<KuroTipas>()
            .FirstOrDefaultAsync(
                item => item.Name == fuelTypeName.Trim(),
                cancellationToken);
        var gearbox = await db.Set<PavarųDėžė>()
            .FirstOrDefaultAsync(
                item => item.Name == gearboxName.Trim(),
                cancellationToken);
        var vehicleType = await db.Set<KėbuloTipas>()
            .FirstOrDefaultAsync(
                item => item.Name == vehicleTypeName.Trim(),
                cancellationToken);

        if (status is null || fuelType is null ||
            gearbox is null || vehicleType is null)
        {
            throw new ArgumentException(
                "Pasirinkite galiojančią automobilio būseną, kuro tipą, pavarų dėžę ir kėbulo tipą.");
        }

        return new CarReferences(status, fuelType, gearbox, vehicleType);
    }

    private static void Apply(
        Automobilis car,
        CreateCarRequest request,
        CarReferences references)
    {
        car.Markė = request.Manufacturer.Trim();
        car.Modelis = request.Model.Trim();
        car.Metai = request.Year;
        car.Rida = request.Mileage;
        car.ValstybiniaiNumeriai = request.LicensePlate.Trim();
        car.VinKodas = request.VinCode.Trim();
        car.ParosKaina = request.PricePerDay;
        car.VietųSkaičius = request.SeatCount;
        car.BagažinėsLitražas = request.BaggageCapacity;
        car.KuroSuvartojimas = request.FuelConsumption;
        car.Būsena = references.Status.IdAutomobilioBūsena;
        car.KuroTipas = references.FuelType.IdKuroTipas;
        car.PavarųDėžė = references.Gearbox.IdPavarųDėžė;
        car.KėbuloTipas = references.VehicleType.IdKėbuloTipas;
        car.BūsenaNavigation = references.Status;
        car.KuroTipasNavigation = references.FuelType;
        car.PavarųDėžėNavigation = references.Gearbox;
        car.KėbuloTipasNavigation = references.VehicleType;
    }

    private static void Apply(
        Automobilis car,
        UpdateCarRequest request,
        CarReferences references)
    {
        car.Markė = request.Manufacturer.Trim();
        car.Modelis = request.Model.Trim();
        car.Metai = request.Year;
        car.Rida = request.Mileage;
        car.ValstybiniaiNumeriai = request.LicensePlate.Trim();
        car.VinKodas = request.VinCode.Trim();
        car.ParosKaina = request.PricePerDay;
        car.VietųSkaičius = request.SeatCount;
        car.BagažinėsLitražas = request.BaggageCapacity;
        car.KuroSuvartojimas = request.FuelConsumption;
        car.Būsena = references.Status.IdAutomobilioBūsena;
        car.KuroTipas = references.FuelType.IdKuroTipas;
        car.PavarųDėžė = references.Gearbox.IdPavarųDėžė;
        car.KėbuloTipas = references.VehicleType.IdKėbuloTipas;
        car.BūsenaNavigation = references.Status;
        car.KuroTipasNavigation = references.FuelType;
        car.PavarųDėžėNavigation = references.Gearbox;
        car.KėbuloTipasNavigation = references.VehicleType;
    }

    private CarManagementResponse Map(Automobilis car) =>
        new(
            car.IdAutomobilis,
            car.Markė,
            car.Modelis,
            car.Metai,
            car.Rida,
            car.ValstybiniaiNumeriai,
            car.VinKodas,
            car.ParosKaina,
            car.VietųSkaičius,
            car.BagažinėsLitražas,
            car.KuroSuvartojimas,
            car.BūsenaNavigation.Name,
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

    private sealed record CarReferences(
        AutomobilioBūsena Status,
        KuroTipas FuelType,
        PavarųDėžė Gearbox,
        KėbuloTipas VehicleType
    );
}
