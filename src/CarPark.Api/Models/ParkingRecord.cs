using System.ComponentModel.DataAnnotations;

namespace CarPark.Api.Models;

public class ParkingRecord
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(16)]
    public string VehicleNumberPlate { get; set; } = string.Empty;

    [Required]
    public VehicleType VehicleType { get; set; }

    public int SpaceNumber { get; set; }

    public DateTime TimeIn { get; set; }

    public DateTime? TimeOut { get; set; }

    public decimal? Charge { get; set; }
}

