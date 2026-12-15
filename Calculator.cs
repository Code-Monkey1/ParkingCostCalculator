namespace ParkingCostCalculator;

public sealed class Calculator
{
    private readonly TariffSettings _settings;
    private readonly IParkingRule[] _rules;

    public Calculator(TariffSettings settings) : this(settings,
        [new GracePeriodRule(), new StandardRateRule(), new WindowCapRule(), new DailyCapRule(), new EarlyBirdRule()])
    {
    }

    public Calculator(TariffSettings settings, IEnumerable<IParkingRule> rules)
    {
        ArgumentNullException.ThrowIfNull(settings);
        _settings = settings;
        _rules = rules.ToArray();
    }

    public CalculationBreakdown Calculate(long entryTimestamp, long exitTimestamp)
    {
        return Calculate(DateTimeOffset.FromUnixTimeSeconds(entryTimestamp), DateTimeOffset.FromUnixTimeSeconds(exitTimestamp));
    }

    public CalculationBreakdown Calculate(DateTimeOffset entry, DateTimeOffset exit)
    {
        if (exit < entry)
        {
            throw new ArgumentException("Exit cannot precede entry.", nameof(exit));
        }

        var context = new CalculationContext(entry.ToUniversalTime(), exit.ToUniversalTime(), _settings);

        foreach (var rule in _rules)
        {
            context = rule.Apply(context);

            if (context.IsComplete)
            {
                break;
            }
        }

        return new CalculationBreakdown(context.Entry, context.Exit, context.Entries);
    }
}
