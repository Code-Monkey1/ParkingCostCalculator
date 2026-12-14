namespace ParkingCostCalculator;

public sealed class WindowCapRule : IParkingRule
{
    public CalculationContext Apply(CalculationContext context)
    {
        foreach (var charge in context.Entries.Where(e => e.IsCharge))
        {
            var cap = charge.Segment!.Window.MaximumCharge;
            if (charge.Amount > cap)
            {
                context = context.Adjust("Window cap", cap - charge.Amount, segment: charge.Segment);
            }
        }

        return context;
    }
}
