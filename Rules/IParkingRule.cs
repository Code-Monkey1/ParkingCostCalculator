namespace ParkingCostCalculator;

public interface IParkingRule
{
    void Apply(CalculationContext context);
}
