namespace RiedaLT.Api.DTOs;

public class PriceCalculationRequest
{
    public int CarId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public List<SelectedServiceRequest> Services { get; set; } = new();
}

public class SelectedServiceRequest
{
    public int ServiceId { get; set; }

    public int Quantity { get; set; }
}