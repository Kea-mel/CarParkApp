using System.ComponentModel.DataAnnotations;

namespace CarPark.Api.Contracts.Requests;

public class VehicleExitRequest
{
    [Required]
    [MaxLength(16)]
    public string VehicleNumberPlate { get; set; } = string.Empty;
}

