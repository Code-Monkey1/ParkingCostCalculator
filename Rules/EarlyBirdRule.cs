namespace ParkingCostCalculator;

public sealed class EarlyBirdRule : IParkingRule
{
    public CalculationContext Apply(CalculationContext context)
    {
        var offer = context.Settings.EarlyBird;
        if (offer is null || context.Entry.Date != context.Exit.Date ||
            context.Entry.TimeOfDay < offer.EntryStart || context.Entry.TimeOfDay >= offer.EntryEnd ||
            context.Exit.TimeOfDay > offer.LatestExit)
        {
            return context;
        }

        var total = context.Total;
        return total > offer.MaximumCharge
            ? context.Adjust("Early bird", offer.MaximumCharge - total)
            : context;
    }
}
