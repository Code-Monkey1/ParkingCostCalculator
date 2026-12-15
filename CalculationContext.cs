using System.Collections.Immutable;

namespace ParkingCostCalculator;

public sealed record CalculationContext
{
    internal CalculationContext(DateTimeOffset entry, DateTimeOffset exit, TariffSettings settings)
    {
        Entry = entry;
        Exit = exit;
        Settings = settings;
    }

    public DateTimeOffset Entry { get; }
    public DateTimeOffset Exit { get; }
    public TariffSettings Settings { get; }
    public ImmutableList<BreakdownEntry> Entries { get; private init; } = [];
    public decimal Total => Entries.Sum(e => e.Amount);
    public bool IsComplete { get; private init; }

    public CalculationContext Charge(ParkingSegment segment, long increments) =>
        this with { Entries = Entries.Add(new ChargeEntry(segment, increments)) };

    public CalculationContext Adjust(string reason, decimal amount) =>
        this with { Entries = Entries.Add(new AdjustmentEntry(reason, amount)) };

    public CalculationContext Adjust(string reason, decimal amount, DateOnly day) =>
        this with { Entries = Entries.Add(new DailyAdjustmentEntry(reason, amount, day)) };

    public CalculationContext Adjust(string reason, decimal amount, ParkingSegment segment) =>
        this with { Entries = Entries.Add(new SegmentAdjustmentEntry(reason, amount, segment)) };

    public CalculationContext Complete() => this with { IsComplete = true };
}
