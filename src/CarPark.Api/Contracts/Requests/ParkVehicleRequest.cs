using System.ComponentModel.DataAnnotations;

namespace CarPark.Api.Contracts.Requests;

public class ParkVehicleRequest
{
    [Required]
    [MaxLength(16)]
    public string VehicleNumberPlate { get; set; } = string.Empty;

    [Required]
    [Range(1, 3)]
    public int VehicleType { get; set; }
}

