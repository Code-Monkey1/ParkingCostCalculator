namespace ParkingCostCalculator;

public sealed class StandardRateRule : IParkingRule
{
    public CalculationContext Apply(CalculationContext context)
    {
        foreach (var segment in StaySegmenter.Split(context.Entry, context.Exit, context.Settings))
        {
            // Every nonempty segment starts at least one increment.
            long ticks = (segment.End - segment.Start).Ticks;
            context = context.Charge(segment, 1 + (ticks - 1) / segment.Window.Increment.Ticks);
        }

        return context;
    }
}
