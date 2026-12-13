namespace ParkingCostCalculator;

public static class StaySegmenter
{
    public static IEnumerable<ParkingSegment> Split(DateTimeOffset entry, DateTimeOffset exit, TariffSettings settings)
    {
        var current = entry.ToUniversalTime();
        exit = exit.ToUniversalTime();
        while (current < exit)
        {
            var window = settings.Windows.First(w => current.TimeOfDay < w.End);
            var remaining = window.End - current.TimeOfDay;
            var end = exit - current <= remaining ? exit : current + remaining;
            yield return new ParkingSegment(current, end, window);
            current = end;
        }
    }
}
