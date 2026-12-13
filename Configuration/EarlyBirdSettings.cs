namespace ParkingCostCalculator;

public sealed record EarlyBirdSettings(
    TimeSpan EntryStart, TimeSpan EntryEnd, TimeSpan LatestExit, decimal MaximumCharge);
