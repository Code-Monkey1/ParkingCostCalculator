namespace ParkingCostCalculator;

public sealed class GracePeriodRule : IParkingRule
{
    public void Apply(CalculationContext context)
    {
        if (context.Exit - context.Entry <= context.Settings.GracePeriod)
        {
            context.Adjust("Grace period", -context.Total);
            context.Complete();
        }
    }
}
