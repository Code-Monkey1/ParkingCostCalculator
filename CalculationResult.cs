namespace ParkingCostCalculator;

public sealed record CalculationResult(CalculationBreakdown Breakdown)
{
    public decimal Total => Breakdown.Total;
}
