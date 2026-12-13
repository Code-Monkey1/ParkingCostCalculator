namespace ParkingCostCalculator;

public sealed class CalculationContext
{
    private readonly List<BreakdownEntry> _entries = [];

    internal CalculationContext(DateTimeOffset entry, DateTimeOffset exit, TariffSettings settings)
    {
        Entry = entry;
        Exit = exit;
        Settings = settings;
        Entries = _entries.AsReadOnly();
    }

    public DateTimeOffset Entry { get; }
    public DateTimeOffset Exit { get; }
    public TariffSettings Settings { get; }
    public IReadOnlyList<BreakdownEntry> Entries { get; }
    public decimal Total => Entries.Sum(e => e.Amount);
    public bool IsComplete { get; private set; }

    public void Charge(ParkingSegment segment, long increments) =>
        _entries.Add(new SegmentCharge(segment, increments));

    public void Adjust(string reason, decimal amount, DateOnly? day = null, ParkingSegment? segment = null) =>
        _entries.Add(new Adjustment(reason, amount, day, segment));

    public void Complete() => IsComplete = true;
}
