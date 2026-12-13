namespace ParkingCostCalculator;

public sealed record TariffWindow(
    TimeSpan Start, TimeSpan End, TimeSpan Increment, decimal PricePerIncrement, decimal MaximumCharge);
