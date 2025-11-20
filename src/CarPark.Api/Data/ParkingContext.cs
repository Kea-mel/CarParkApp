using CarPark.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CarPark.Api.Data;

public class ParkingContext(DbContextOptions<ParkingContext> options) : DbContext(options)
{
    public const int DefaultCapacity = 10;

    public DbSet<ParkingSpace> ParkingSpaces => Set<ParkingSpace>();
    public DbSet<ParkingRecord> ParkingRecords => Set<ParkingRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ParkingSpace>()
            .HasData(Enumerable.Range(1, DefaultCapacity)
                .Select(spaceNumber => new ParkingSpace
                {
                    SpaceNumber = spaceNumber,
                    IsOccupied = false
                }));

        modelBuilder.Entity<ParkingRecord>()
            .Property(record => record.VehicleType)
            .HasConversion<int>();
    }
}

