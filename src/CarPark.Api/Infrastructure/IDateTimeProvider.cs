namespace CarPark.Api.Infrastructure;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}

