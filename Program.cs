namespace ParkingCostCalculator;

internal static class Program
{
    public static void Main(string[] args)
    {
        var calculator = new Calculator(TariffSettings.Default);
        var entry = new DateTimeOffset(2026, 12, 25, 8, 30, 0, TimeSpan.Zero);
        var exit = new DateTimeOffset(2026, 12, 25, 17, 0, 0, TimeSpan.Zero);

        CalculationResult result = calculator.Calculate(entry, exit);
        Console.WriteLine(result.Breakdown);
    }
}
