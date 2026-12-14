namespace ParkingCostCalculator;

public sealed class GracePeriodRule : IParkingRule
{
    public CalculationContext Apply(CalculationContext context)
    {
        if (context.Exit - context.Entry <= context.Settings.GracePeriod)
        {
            return context.Adjust("Grace period", -context.Total).Complete();
        }

        return context;
    }
}
