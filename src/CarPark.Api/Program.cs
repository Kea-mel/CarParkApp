using CarPark.Api.Data;
using CarPark.Api.Infrastructure;
using CarPark.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ParkingContext>(options =>
    options.UseInMemoryDatabase("CarParkDb"));

builder.Services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
builder.Services.AddScoped<IParkingService, ParkingService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

// Initialize database with parking spaces
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ParkingContext>();
    
    if (context.ParkingSpaces.Any() is false)
    {
        var parkingSpaces = Enumerable.Range(1, ParkingContext.DefaultCapacity)
            .Select(i => new CarPark.Api.Models.ParkingSpace
            {
                SpaceNumber = i,
                IsOccupied = false
            });
        
        context.ParkingSpaces.AddRange(parkingSpaces);
        context.SaveChanges();
    }
}

app.Run();