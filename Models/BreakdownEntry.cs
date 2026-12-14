using System.Diagnostics.CodeAnalysis;

namespace ParkingCostCalculator;

public sealed record BreakdownEntry
{
    private BreakdownEntry(string reason, decimal amount, DateOnly? day, ParkingSegment? segment, long increments)
    {
        Reason = reason;
        Amount = amount;
        Segment = segment;
        Day = segment is null ? day : DateOnly.FromDateTime(segment.Start.UtcDateTime);
        Increments = increments;
    }

    public string Reason { get; }
    public decimal Amount { get; }
    public DateOnly? Day { get; }
    public ParkingSegment? Segment { get; }
    public long Increments { get; }

    [MemberNotNullWhen(true, nameof(Segment))]
    public bool IsCharge => Segment is not null && Increments > 0;

    public static BreakdownEntry Charge(ParkingSegment segment, long increments)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(increments);
        return new("Standard rate", increments * segment.Window.PricePerIncrement, null, segment, increments);
    }

    public static BreakdownEntry Adjustment(string reason, decimal amount, DateOnly? day, ParkingSegment? segment) =>
        new(reason, amount, day, segment, 0);
}
