using CarPark.Api.Contracts.Responses;
using CarPark.Api.Data;
using CarPark.Api.Infrastructure;
using CarPark.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CarPark.Api.Services;

public class ParkingService(
    ParkingContext context,
    IDateTimeProvider clock,
    ILogger<ParkingService> logger) : IParkingService
{
    private static readonly IReadOnlyDictionary<VehicleType, decimal> RatePerMinute = new Dictionary<VehicleType, decimal>
    {
        { VehicleType.Small, 0.10m },
        { VehicleType.Medium, 0.20m },
        { VehicleType.Large, 0.40m }
    };

    private const decimal FiveMinuteSurcharge = 1m;

    public async Task<ParkVehicleResponse> ParkVehicleAsync(string vehicleNumberPlate, VehicleType vehicleType, CancellationToken cancellationToken)
    {
        var formattedNumberPlate = FormatNumberPlate(vehicleNumberPlate);
        logger.LogInformation("Attempting to park vehicle {Vehicle}", formattedNumberPlate);

        var existingRecord = await context.ParkingRecords
            .FirstOrDefaultAsync(parkingRecord => parkingRecord.VehicleNumberPlate == formattedNumberPlate 
                                                  && parkingRecord.TimeOut == null, cancellationToken);

        if (existingRecord != null)
        {
            throw new InvalidOperationException($"Vehicle {formattedNumberPlate} is already parked.");
        }

        var availableSpace = await context.ParkingSpaces
            .OrderBy(space => space.SpaceNumber)
            .FirstOrDefaultAsync(space => !space.IsOccupied, cancellationToken);

        if (availableSpace is null)
        {
            throw new InvalidOperationException("No parking spaces are currently available.");
        }

        availableSpace.IsOccupied = true;
        availableSpace.VehicleNumberPlate = formattedNumberPlate;

        var timeIn = clock.UtcNow;
        var record = new ParkingRecord
        {
            VehicleNumberPlate = formattedNumberPlate,
            VehicleType = vehicleType,
            SpaceNumber = availableSpace.SpaceNumber,
            TimeIn = timeIn
        };

        context.ParkingRecords.Add(record);
        await context.SaveChangesAsync(cancellationToken);

        return new ParkVehicleResponse
        {
            VehicleNumberPlate = formattedNumberPlate,
            SpaceNumber = availableSpace.SpaceNumber,
            TimeIn = timeIn
        };
    }

    public async Task<ParkingStatusResponse> GetStatusAsync(CancellationToken cancellationToken)
    {
        var available = await context.ParkingSpaces.CountAsync(space => !space.IsOccupied, cancellationToken);
        var occupied = await context.ParkingSpaces.CountAsync(space => space.IsOccupied, cancellationToken);

        return new ParkingStatusResponse
        {
            AvailableSpaces = available,
            OccupiedSpaces = occupied
        };
    }

    public async Task<VehicleExitResponse> ExitVehicleAsync(string vehicleNumberPlate, CancellationToken cancellationToken)
    {
        var formattedNumberPlate = FormatNumberPlate(vehicleNumberPlate);
        logger.LogInformation("Processing exit for vehicle {Vehicle}", formattedNumberPlate);

        var activeRecord = await context.ParkingRecords
            .FirstOrDefaultAsync(record => record.VehicleNumberPlate == formattedNumberPlate 
                                           && record.TimeOut == null, cancellationToken);

        if (activeRecord is null)
        {
            throw new InvalidOperationException($"Vehicle {formattedNumberPlate} is not currently parked.");
        }

        var space = await context.ParkingSpaces
            .FirstOrDefaultAsync(parkingSpace => parkingSpace.SpaceNumber == activeRecord.SpaceNumber, cancellationToken);

        if (space is null)
        {
            throw new InvalidOperationException("Could not locate the allocated parking space.");
        }

        var timeOut = clock.UtcNow;
        var charge = CalculateCharge(activeRecord.VehicleType, activeRecord.TimeIn, timeOut);

        activeRecord.TimeOut = timeOut;
        activeRecord.Charge = charge;

        space.IsOccupied = false;
        space.VehicleNumberPlate = null;

        await context.SaveChangesAsync(cancellationToken);

        return new VehicleExitResponse
        {
            VehicleNumberPlate = formattedNumberPlate,
            VehicleCharge = decimal.ToDouble(charge),
            TimeIn = activeRecord.TimeIn,
            TimeOut = timeOut
        };
    }

    private static string FormatNumberPlate(string vehicleNumberPlates)
    {
        if (string.IsNullOrWhiteSpace(vehicleNumberPlates))
        {
            throw new ArgumentException("Vehicle number plates must be provided.", nameof(vehicleNumberPlates));
        }

        return vehicleNumberPlates.Trim().ToUpperInvariant();
    }

    private static decimal CalculateCharge(VehicleType vehicleType, DateTime timeIn, DateTime timeOut)
    {
        if (!RatePerMinute.TryGetValue(vehicleType, out var ratePerMinute))
        {
            throw new ArgumentOutOfRangeException(nameof(vehicleType), "Unsupported vehicle type.");
        }

        if (timeOut <= timeIn)
        {
            timeOut = timeIn.AddMinutes(1);
        }

        var totalMinutes = Math.Max(1, (int)Math.Ceiling((timeOut - timeIn).TotalMinutes));
        var baseCharge = totalMinutes * ratePerMinute;
        var surchargeBlocks = totalMinutes / 5;
        var additionalCharge = surchargeBlocks * FiveMinuteSurcharge;

        return baseCharge + additionalCharge;
    }
}

