namespace ParkingCostCalculator;

public sealed class WindowCapRule : IParkingRule
{
    public CalculationContext Apply(CalculationContext context)
    {
        var charges = context.Entries.OfType<ChargeEntry>();

        foreach (var charge in charges)
        {
            var cap = charge.Segment.Window.MaximumCharge;
            if (charge.Amount > cap)
            {
                context = context.Adjust("Window cap", cap - charge.Amount, segment: charge.Segment);
            }
        }

        return context;
    }
}
