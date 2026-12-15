using System.Globalization;

namespace ParkingCostCalculator;

internal static class Program
{
    public static void Main()
    {
        var calc = new Calculator(TariffSettings.Default, Calculator.DefaultRules);
        var date = new DateOnly(2026, 12, 25);

        ShowExample(calc, date, "12:00", "12:15");
        ShowExample(calc, date, "12:00", "12:16");
        ShowExample(calc, date, "07:45", "08:15");
        ShowExample(calc, date, "08:30", "17:00");
        ShowExample(calc, date, "08:00", "21:00");
        ShowExample(calc, date, "23:30", "00:30", exitsNextDay: true);
    }

    private static void ShowExample(Calculator calculator,
                                    DateOnly date,
                                    string entryTime,
                                    string exitTime,
                                    bool exitsNextDay = false)
    {
        var exitDate = exitsNextDay ? date.AddDays(1) : date;
        var entry = AtUtc(date, entryTime);
        var exit = AtUtc(exitDate, exitTime);
        var exitLabel = exitsNextDay ? $"{exitTime} the following day" : exitTime;
        Calculation calculation = calculator.Calculate(entry, exit);

        Console.WriteLine($"{entryTime} → {exitLabel}");
        Console.WriteLine(calculation);
        Console.WriteLine();
    }

    private static DateTimeOffset AtUtc(DateOnly date, string time)
    {
        var clockTime = TimeOnly.ParseExact(time, "HH:mm", CultureInfo.InvariantCulture);
        return new DateTimeOffset(date, clockTime, TimeSpan.Zero);
    }
}
