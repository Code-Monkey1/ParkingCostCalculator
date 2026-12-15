namespace ParkingCostCalculator;

public abstract record BreakdownEntry
{
    protected BreakdownEntry(string reason, decimal amount)
    {
        Reason = reason;
        Amount = amount;
    }

    public string Reason { get; }
    public decimal Amount { get; }
}

public sealed record ChargeEntry : BreakdownEntry, IDatedBreakdownEntry
{
    public ChargeEntry(ParkingSegment segment, long increments)
        : base("Standard rate", CalculateAmount(segment, increments))
    {
        Segment = segment;
        Increments = increments;
    }

    public ParkingSegment Segment { get; }
    public long Increments { get; }
    public DateOnly Day => DateOnly.FromDateTime(Segment.Start.UtcDateTime);

    private static decimal CalculateAmount(ParkingSegment segment, long increments)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(increments);
        return increments * segment.Window.PricePerIncrement;
    }
}

public record AdjustmentEntry(string Reason, decimal Amount) : BreakdownEntry(Reason, Amount);

public sealed record DailyAdjustmentEntry(string Reason, decimal Amount, DateOnly Day) : AdjustmentEntry(Reason, Amount), IDatedBreakdownEntry;

public sealed record SegmentAdjustmentEntry : AdjustmentEntry, IDatedBreakdownEntry
{
    public SegmentAdjustmentEntry(string reason, decimal amount, ParkingSegment segment) : base(reason, amount)
    {
        Segment = segment;
    }

    public ParkingSegment Segment { get; }
    public DateOnly Day => DateOnly.FromDateTime(Segment.Start.UtcDateTime);
}

internal interface IDatedBreakdownEntry
{
    DateOnly Day { get; }
    decimal Amount { get; }
}
