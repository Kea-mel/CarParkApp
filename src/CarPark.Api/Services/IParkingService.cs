using CarPark.Api.Contracts.Responses;
using CarPark.Api.Models;

namespace CarPark.Api.Services;

public interface IParkingService
{
    Task<ParkVehicleResponse> ParkVehicleAsync(string vehicleNumberPlate, VehicleType vehicleType, CancellationToken cancellationToken);
    Task<ParkingStatusResponse> GetStatusAsync(CancellationToken cancellationToken);
    Task<VehicleExitResponse> ExitVehicleAsync(string vehicleNumberPlate, CancellationToken cancellationToken);
}

