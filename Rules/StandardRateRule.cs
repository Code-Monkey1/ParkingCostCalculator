namespace ParkingCostCalculator;

public sealed class StandardRateRule : IParkingRule
{
    public CalculationContext Apply(CalculationContext context)
    {
        foreach (var segment in StaySegmenter.Split(context.Entry, context.Exit, context.Settings))
        {
            long durationTicks = (segment.End - segment.Start).Ticks;
            long incrementTicks = segment.Window.Increment.Ticks;

            // Count the full billing increments.
            long increments = durationTicks / incrementTicks;

            // Bill any leftover time as one more increment.
            if (durationTicks % incrementTicks > 0)
            {
                increments++;
            }

            context = context.Charge(segment, increments);
        }

        return context;
    }
}
