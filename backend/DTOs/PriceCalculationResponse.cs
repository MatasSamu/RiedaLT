namespace RiedaLT.Api.DTOs;

public class PriceCalculationResponse
{
    public int RentalDays { get; set; }

    public decimal BaseDailyPrice { get; set; }

    public decimal BasePrice { get; set; }

    public decimal TariffAdjustment { get; set; }

    public decimal RentalPrice { get; set; }

    public decimal ServicesPrice { get; set; }

    public decimal TotalPrice { get; set; }

    public List<DailyPriceResponse> DailyPrices { get; set; } = new();

    public List<ServicePriceResponse> Services { get; set; } = new();
}

public class DailyPriceResponse
{
    public DateOnly Date { get; set; }

    public decimal Coefficient { get; set; }

    public decimal Price { get; set; }
}

public class ServicePriceResponse
{
    public int ServiceId { get; set; }

    public string Name { get; set; } = "";

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TotalPrice { get; set; }
}