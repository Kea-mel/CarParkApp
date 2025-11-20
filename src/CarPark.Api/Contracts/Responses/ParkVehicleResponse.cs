namespace CarPark.Api.Contracts.Responses;

public class ParkVehicleResponse
{
    public string VehicleNumberPlate { get; init; } = string.Empty;
    public int SpaceNumber { get; init; }
    public DateTime TimeIn { get; init; }
}

