using CarPark.Api.Data;
using CarPark.Api.Infrastructure;
using CarPark.Api.Models;
using CarPark.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace CarPark.Tests.ServicesTests;

public class ParkingServiceTests
{
    private readonly Mock<ILogger<ParkingService>> _loggerMock = new();
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock;

    public ParkingServiceTests()
    {
        _dateTimeProviderMock = new Mock<IDateTimeProvider>();
        _dateTimeProviderMock.Setup(date => date.UtcNow)
            .Returns(new DateTime());
    }
    
    [Fact]
    public async Task ParkVehicle_WhenAllocatesFirstAvailableSpace_ReturnResponse()
    {
        //Arrange
        await using var context = CreateContext(nameof(ParkVehicle_WhenAllocatesFirstAvailableSpace_ReturnResponse));
        var service = new ParkingService(context, _dateTimeProviderMock.Object, _loggerMock.Object);

        //Act
        var response = await service.ParkVehicleAsync("ABC123", VehicleType.Small, CancellationToken.None);

        //Assert
        Assert.Equal(1, response.SpaceNumber);
        Assert.Equal(_dateTimeProviderMock.Object.UtcNow, response.TimeIn);
    }

    [Fact]
    public async Task ParkVehicle_WhenVehicleAlreadyParked_ThrowsException()
    {
        //Arrange
        await using var context = CreateContext(nameof(ParkVehicle_WhenVehicleAlreadyParked_ThrowsException));
        var service = new ParkingService(context, _dateTimeProviderMock.Object, _loggerMock.Object);

        //Act
        await service.ParkVehicleAsync("ABC123", VehicleType.Small, CancellationToken.None);

        //Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.ParkVehicleAsync("abc123", VehicleType.Small, CancellationToken.None));
    }

    [Fact]
    public async Task ExitVehicle_WhenComputesChargeWithSurcharges_ReturnResponse()
    {
        //Arrange
        await using var context = CreateContext(nameof(ExitVehicle_WhenComputesChargeWithSurcharges_ReturnResponse));
        var service = new ParkingService(context, _dateTimeProviderMock.Object, _loggerMock.Object);

        await service.ParkVehicleAsync("ABC123", VehicleType.Small, CancellationToken.None);
        
        _dateTimeProviderMock.Setup(date => date.UtcNow)
            .Returns(new DateTime().AddMinutes(11));

        //Act
        var response = await service.ExitVehicleAsync("ABC123", CancellationToken.None);

        //Assert
        Assert.Equal(3.10, Math.Round(response.VehicleCharge, 2));
        Assert.Equal(_dateTimeProviderMock.Object.UtcNow, response.TimeOut);
    }

    [Fact]
    public async Task GetStatus_ReturnsAvailableAndOccupiedCounts()
    {
        //Arrange
        await using var context = CreateContext(nameof(GetStatus_ReturnsAvailableAndOccupiedCounts));
        var service = new ParkingService(context, _dateTimeProviderMock.Object, _loggerMock.Object);

        //Act
        await service.ParkVehicleAsync("ABC123", VehicleType.Small, CancellationToken.None);
        await service.ParkVehicleAsync("DEF456", VehicleType.Medium, CancellationToken.None);

        var status = await service.GetStatusAsync(CancellationToken.None);

        //Assert
        Assert.Equal(ParkingContext.DefaultCapacity - 2, status.AvailableSpaces);
        Assert.Equal(2, status.OccupiedSpaces);
    }

    private static ParkingContext CreateContext(string databaseName)
    {
        var options = new DbContextOptionsBuilder<ParkingContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        var context = new ParkingContext(options);
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();
        return context;
    }
}

