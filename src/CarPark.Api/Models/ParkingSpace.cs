using System.ComponentModel.DataAnnotations;

namespace CarPark.Api.Models;

public class ParkingSpace
{
    [Key]
    public int SpaceNumber { get; set; }

    public bool IsOccupied { get; set; }

    [MaxLength(16)]
    public string? VehicleNumberPlate { get; set; }
}

