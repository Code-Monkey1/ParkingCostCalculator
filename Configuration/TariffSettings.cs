namespace ParkingCostCalculator;

public sealed class TariffSettings
{
    public static TariffSettings Default { get; } = new TariffSettings(
        [
            new TariffWindow(TimeSpan.Zero, TimeSpan.FromHours(8), TimeSpan.FromHours(1), 2m, 6m),
            new TariffWindow(TimeSpan.FromHours(8), TimeSpan.FromHours(18), TimeSpan.FromMinutes(30), 3m, 18m),
            new TariffWindow(TimeSpan.FromHours(18), TimeSpan.FromDays(1), TimeSpan.FromHours(1), 2m, 6m)
        ],
        gracePeriod: TimeSpan.FromMinutes(15),
        dailyMaximum: 20m,
        new EarlyBirdSettings(TimeSpan.FromHours(8), TimeSpan.FromHours(9), TimeSpan.FromHours(18), MaximumCharge: 14m));

    public IReadOnlyList<TariffWindow> Windows { get; }
    public TimeSpan GracePeriod { get; }
    public decimal DailyMaximum { get; }
    public EarlyBirdSettings? EarlyBird { get; }

    public TariffSettings(IEnumerable<TariffWindow> windows,
                          TimeSpan gracePeriod,
                          decimal dailyMaximum,
                          EarlyBirdSettings? earlyBird = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(gracePeriod, TimeSpan.Zero);
        ArgumentOutOfRangeException.ThrowIfNegative(dailyMaximum);
        var sorted = windows.OrderBy(w => w?.Start).ToList();
        var nextStart = TimeSpan.Zero;
        foreach (var window in sorted)
        {
            ArgumentNullException.ThrowIfNull(window);
            if (window.Start != nextStart || window.End <= window.Start)
            {
                throw new ArgumentException("Windows must be consecutive and have positive duration.", nameof(windows));
            }

            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(window.Increment, TimeSpan.Zero);
            ArgumentOutOfRangeException.ThrowIfNegative(window.PricePerIncrement);
            ArgumentOutOfRangeException.ThrowIfNegative(window.MaximumCharge);
            nextStart = window.End;
        }

        if (nextStart != TimeSpan.FromDays(1))
        {
            throw new ArgumentException("Windows must cover the full UTC day.", nameof(windows));
        }

        if (earlyBird is not null)
        {
            if (earlyBird.EntryStart < TimeSpan.Zero || earlyBird.EntryStart >= earlyBird.EntryEnd ||
                earlyBird.EntryEnd > earlyBird.LatestExit || earlyBird.LatestExit > TimeSpan.FromDays(1))
            {
                throw new ArgumentException("Invalid early bird entry or exit times.", nameof(earlyBird));
            }

            ArgumentOutOfRangeException.ThrowIfNegative(earlyBird.MaximumCharge);
        }

        Windows = sorted.AsReadOnly();
        GracePeriod = gracePeriod;
        DailyMaximum = dailyMaximum;
        EarlyBird = earlyBird;
    }
}
