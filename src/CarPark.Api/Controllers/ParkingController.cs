using CarPark.Api.Contracts.Requests;
using CarPark.Api.Contracts.Responses;
using CarPark.Api.Models;
using CarPark.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CarPark.Api.Controllers;

[ApiController]
[Route("parking")]
public class ParkingController(IParkingService parkingService, ILogger<ParkingController> logger) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ParkVehicleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ParkVehicle([FromBody] ParkVehicleRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var vehicleType = (VehicleType)request.VehicleType;
            if (!Enum.IsDefined(vehicleType))
            {
                return BadRequest("VehicleType must be 1 (Small), 2 (Medium) or 3 (Large).");
            }

            var response = await parkingService.ParkVehicleAsync(request.VehicleNumberPlate, vehicleType, cancellationToken);
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning(ex, "Unable to park vehicle.");
            return BadRequest(new ProblemDetails
            {
                Title = "Unable to park vehicle.",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
    }

    [HttpGet]
    [ProducesResponseType(typeof(ParkingStatusResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStatus(CancellationToken cancellationToken)
    {
        var response = await parkingService.GetStatusAsync(cancellationToken);
        return Ok(response);
    }

    [HttpPost("exit")]
    [ProducesResponseType(typeof(VehicleExitResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ExitVehicle([FromBody] VehicleExitRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var response = await parkingService.ExitVehicleAsync(request.VehicleNumberPlate, cancellationToken);
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning(ex, "Unable to exit vehicle.");
            return BadRequest(new ProblemDetails
            {
                Title = "Unable to exit vehicle.",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
    }
}

