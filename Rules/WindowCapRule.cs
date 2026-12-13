namespace ParkingCostCalculator;

public sealed class WindowCapRule : IParkingRule
{
    public void Apply(CalculationContext context)
    {
        foreach (var charge in context.Entries.OfType<SegmentCharge>().ToArray())
        {
            var cap = charge.Segment.Window.MaximumCharge;
            if (charge.Amount > cap)
                context.Adjust("Window cap", cap - charge.Amount, charge.Day, charge.Segment);
        }
    }
}
