namespace RiedaLT.Api.DTOs;
public class CreateReservationRequest : PriceCalculationRequest
{
    public string PickupLocation { get; set; } = "";
    public string ReturnLocation { get; set; } = "";
    public decimal ExpectedTotalPrice { get; set; }
}
