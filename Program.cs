namespace ParkingCostCalculator;

internal static class Program
{
    public static void Main(string[] args)
    {
        var calculator = new Calculator(TariffSettings.Default);
        var entryTimestamp = new DateTimeOffset(new DateTime(2026, 12, 25, 8, 30, 0), TimeSpan.Zero).ToUniversalTime().ToUnixTimeSeconds();
        var exitTimestamp = new DateTimeOffset(new DateTime(2026, 12, 25, 17, 0, 0), TimeSpan.Zero).ToUniversalTime().ToUnixTimeSeconds();

        Console.WriteLine($"Entry Timestamp:\t{entryTimestamp}");
        Console.WriteLine($"Exit  Timestamp:\t{exitTimestamp}");

        CalculationBreakdown result = calculator.Calculate(entryTimestamp, exitTimestamp);
        Console.WriteLine("---------------------------------------");
        Console.WriteLine(result);
        Console.WriteLine("---------------------------------------");
    }
}
