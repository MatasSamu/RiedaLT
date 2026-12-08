namespace RiedaLT.Api.DTOs;

/// <summary>Full car details used by the employee management screen.</summary>
public sealed record CarManagementResponse(
    int Id,
    string Manufacturer,
    string Model,
    int Year,
    double Mileage,
    string LicensePlate,
    string VinCode,
    decimal PricePerDay,
    int SeatCount,
    double BaggageCapacity,
    double FuelConsumption,
    string Status,
    string FuelType,
    string Gearbox,
    string VehicleType,
    string? PhotoUrl
);
