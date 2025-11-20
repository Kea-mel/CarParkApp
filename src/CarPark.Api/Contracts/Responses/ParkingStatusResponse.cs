namespace CarPark.Api.Contracts.Responses;

public class ParkingStatusResponse
{
    public int AvailableSpaces { get; init; }
    public int OccupiedSpaces { get; init; }
}

