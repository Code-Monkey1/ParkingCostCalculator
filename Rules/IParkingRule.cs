namespace ParkingCostCalculator;

public interface IParkingRule
{
    CalculationContext Apply(CalculationContext context);
}
