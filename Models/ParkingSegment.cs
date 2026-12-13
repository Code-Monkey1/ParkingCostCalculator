namespace ParkingCostCalculator;

public sealed record ParkingSegment(DateTimeOffset Start, DateTimeOffset End, TariffWindow Window);
