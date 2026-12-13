namespace ParkingCostCalculator;

public abstract record BreakdownEntry(decimal Amount, DateOnly? Day);

public sealed record SegmentCharge(ParkingSegment Segment, long Increments)
    : BreakdownEntry(Increments * Segment.Window.PricePerIncrement, DateOnly.FromDateTime(Segment.Start.UtcDateTime));

public sealed record Adjustment(string Reason, decimal Amount, DateOnly? Day, ParkingSegment? Segment)
    : BreakdownEntry(Amount, Day);
