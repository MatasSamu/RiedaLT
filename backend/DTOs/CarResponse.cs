namespace RiedaLT.Api.DTOs;

/// <summary>Car information available to search, compare, and detail views.</summary>
public sealed record CarResponse(
    int Id,
    string Manufacturer,
    string Model,
    int Year,
    double Mileage,
    decimal PricePerDay,
    int SeatCount,
    double BaggageCapacity,
    double FuelConsumption,
    string FuelType,
    string Gearbox,
    string VehicleType,
    string? PhotoUrl
);
