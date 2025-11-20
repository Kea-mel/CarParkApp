# Car Park Management API

## Overview
- ASP.NET Core 9 Web API that manages parking spaces for small, medium and large cars
- Uses Entity Framework Core with an in-memory database (pre-seeded with 10 spaces)
- Implements the three endpoints defined in the assignment brief and includes basic validation/error handling
- Unit tests cover the core service logic (allocation, duplicate detection, charging rules, capacity status)

## Getting Started
1. Install the .NET 9 SDK
2. Restore dependencies and run tests:
   ```
   dotnet test
   ```
3. Run the API:
   ```
   dotnet run --project src/CarPark.Api/CarPark.Api.csproj
   ```
4. The API listens on `https://localhost:5000` (or the port shown in console output). Swagger UI is available at `/swagger`

## Endpoints
| Method | Route           | Description |
| ------ | --------------- | ----------- |
| `POST` | `/parking`      | Allocates the first available bay to `{ VehicleNumberPlate, VehicleType }`. Returns `{ VehicleNumberPlate, SpaceNumber, TimeIn }`. |
| `GET`  | `/parking`      | Returns `{ AvailableSpaces, OccupiedSpaces }`. |
| `POST` | `/parking/exit` | De-allocates the bay for `{ VehicleNumberPlate }` and returns `{ VehicleNumberPlate, VehicleCharge, TimeIn, TimeOut }`. |

`VehicleType` must be one of: 
   `1 = Small`
   `2 = Medium`
   `3 = Large`

## Charging Rules
- Per-minute rates: Small £0.10, Medium £0.20, Large £0.40
- Minutes are rounded up (minimum 1 minute billed)
- A £1 surcharge is added for each completed 5-minute block

## Assumptions
- The car park has a fixed capacity of 10 spaces; adjust `ParkingContext.DefaultCapacity` if needed
- Registrations are stored upper-cased and trimmed; duplicates across casing/spaces are treated as the same vehicle
- In-memory storage is sufficient for this exercise, so no external DB is required

## Questions / Next Steps
- Should capacity be configurable via environment variables or appsettings?

