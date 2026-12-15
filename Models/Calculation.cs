using System.Collections.Immutable;
using System.Globalization;
using System.Text;

namespace ParkingCostCalculator;

public sealed class Calculation
{
    internal Calculation(DateTimeOffset entry, DateTimeOffset exit, ImmutableList<BreakdownEntry> entries)
    {
        Entry = entry;
        Exit = exit;
        Entries = entries;
        Total = Entries.Sum(e => e.Amount);
    }

    public DateTimeOffset Entry { get; }
    public DateTimeOffset Exit { get; }
    public IReadOnlyList<BreakdownEntry> Entries { get; }
    public decimal Total { get; }

    public override string ToString()
    {
        var report = new StringBuilder();
        report.AppendLine($"Parking from {Stamp(Entry)} to {Stamp(Exit)} UTC");
        foreach (var entry in Entries)
        {
            if (entry is ChargeEntry charge)
            {
                var window = charge.Segment.Window;
                var minutes = (window.Increment.Ticks / (decimal)TimeSpan.TicksPerMinute)
                    .ToString("G", CultureInfo.InvariantCulture);
                report.Append($"{Range(charge.Segment)}  {charge.Increments} × {Money(window.PricePerIncrement)} per {minutes} min");
            }
            else
            {
                report.Append(entry.Reason);
                if (entry is SegmentAdjustmentEntry segmentAdjustment)
                {
                    report.Append($" for {Range(segmentAdjustment.Segment)}");
                }
                else if (entry is DailyAdjustmentEntry dailyAdjustment)
                {
                    report.Append($" for {dailyAdjustment.Day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}");
                }
            }
            report.AppendLine($"  {Money(entry.Amount)}");
        }
        return report.Append($"Total  {Money(Total)}").ToString();
    }

    private static string Range(ParkingSegment segment) => $"[{Stamp(segment.Start)} – {Stamp(segment.End)}]";
    private static string Stamp(DateTimeOffset time) =>
        time.ToString("yyyy-MM-dd HH:mm:ss.FFFFFFF", CultureInfo.InvariantCulture);
    private static string Money(decimal amount) =>
        amount.ToString("$0.00##########################;-$0.00##########################", CultureInfo.InvariantCulture);
}
