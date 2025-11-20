namespace CarPark.Api.Contracts.Responses;

public class VehicleExitResponse
{
    public string VehicleNumberPlate { get; init; } = string.Empty;
    public double VehicleCharge { get; init; }
    public DateTime TimeIn { get; init; }
    public DateTime TimeOut { get; init; }
}

