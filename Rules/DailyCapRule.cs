namespace ParkingCostCalculator;

public sealed class DailyCapRule : IParkingRule
{
    public CalculationContext Apply(CalculationContext context)
    {
        var cap = context.Settings.DailyMaximum;
        var days = context.Entries.Where(e => e.Day.HasValue).GroupBy(e => e.Day);
        foreach (var day in days)
        {
            decimal subtotal = day.Sum(e => e.Amount);
            if (subtotal > cap)
            {
                context = context.Adjust("Daily cap", cap - subtotal, day.Key);
            }
        }

        return context;
    }
}
