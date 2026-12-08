using System.ComponentModel.DataAnnotations;

namespace RiedaLT.Api.DTOs;

/// <summary>Data required to add a car to the rental fleet.</summary>
public sealed record CreateCarRequest
{
    [Required, MaxLength(255)]
    public required string Manufacturer { get; init; }

    [Required, MaxLength(255)]
    public required string Model { get; init; }

    [Range(1900, 2100)]
    public int Year { get; init; }

    [Range(0, 10000000)]
    public double Mileage { get; init; }

    [Required, MaxLength(255)]
    public required string LicensePlate { get; init; }

    [Required, MaxLength(255)]
    public required string VinCode { get; init; }

    [Range(
        typeof(decimal),
        "0.01",
        "999999.99",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true)]
    public decimal PricePerDay { get; init; }

    [Range(1, 50)]
    public int SeatCount { get; init; }

    [Range(0, 100000)]
    public double BaggageCapacity { get; init; }

    [Range(
        typeof(double),
        "0.01",
        "1000",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true)]
    public double FuelConsumption { get; init; }

    [Required]
    public required string Status { get; init; }

    [Required]
    public required string FuelType { get; init; }

    [Required]
    public required string Gearbox { get; init; }

    [Required]
    public required string VehicleType { get; init; }
}
