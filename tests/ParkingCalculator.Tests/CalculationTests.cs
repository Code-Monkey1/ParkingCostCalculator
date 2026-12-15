global using ParkingCostCalculator;
global using AwesomeAssertions;
global using static ParkingCalculator.Tests.Fixture;

using System.Globalization;

namespace ParkingCalculator.Tests;

internal static class Fixture
{
    public static DateTimeOffset At(string time)
    {
        var clockTime = TimeOnly.ParseExact(time, "HH:mm", CultureInfo.InvariantCulture);
        return new DateTimeOffset(2026, 12, 25, clockTime.Hour, clockTime.Minute, 0, TimeSpan.Zero);
    }

    public static TimeSpan Hours(int hours) => TimeSpan.FromHours(hours);

    public static TariffWindow Window(int start, int end) =>
        new(Hours(start), Hours(end), TimeSpan.FromMinutes(20), 1.25m, 5m);

    public static Calculation Price(DateTimeOffset entry, DateTimeOffset exit) =>
        new Calculator(TariffSettings.Default, Calculator.DefaultRules).Calculate(entry, exit);
}

public class CalculationTests
{
    [Theory]
    [InlineData("12:00", "12:15", 0, 0)]
    [InlineData("12:00", "12:16", 0, 3)]
    [InlineData("07:45", "08:15", 0, 5)]
    [InlineData("08:30", "17:00", 0, 14)]
    [InlineData("08:00", "21:00", 0, 20)]
    [InlineData("23:30", "00:30", 1, 4)]
    [InlineData("12:00", "12:00", 0, 0)]
    [InlineData("07:55", "08:05", 0, 0)]
    [InlineData("07:50", "08:10", 0, 5)]
    [InlineData("17:30", "18:00", 0, 3)]
    [InlineData("17:30", "18:01", 0, 5)]
    [InlineData("08:00", "18:00", 0, 14)]
    [InlineData("08:59", "18:00", 0, 14)]
    [InlineData("09:00", "18:00", 0, 18)]
    [InlineData("08:00", "18:01", 0, 20)]
    [InlineData("08:30", "09:00", 0, 3)]
    [InlineData("00:00", "00:00", 1, 20)]
    [InlineData("00:00", "00:00", 2, 40)]
    [InlineData("08:30", "09:00", 1, 32)]
    [InlineData("00:00", "08:00", 0, 6)]
    [InlineData("18:00", "00:00", 1, 6)]
    public void Calculates_stay(string entry, string exit, int daysLater, int expected)
    {
        var result = Price(At(entry), At(exit).AddDays(daysLater));
        result.Total.Should().Be(expected);
        result.Entries.Sum(e => e.Amount).Should().Be(result.Total);
    }

    [Fact]
    public void One_tick_past_a_boundary_matters()
    {
        Price(At("12:00"), At("12:15").AddTicks(1)).Total.Should().Be(3);
        Price(At("12:00"), At("12:30")).Total.Should().Be(3);
        Price(At("12:00"), At("12:30").AddTicks(1)).Total.Should().Be(6);
        Price(At("08:00"), At("18:00").AddTicks(1)).Total.Should().Be(20);
    }

    [Fact]
    public void Rejects_reversed_stay() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Price(At("12:00"), At("11:00")));

    [Fact]
    public void Single_window_cap_resets_at_utc_midnight()
    {
        var settings = new TariffSettings([Window(0, 24)], TimeSpan.Zero, 20m);
        var result = new Calculator(settings, Calculator.DefaultRules).Calculate(At("22:00"), At("02:00").AddDays(1));

        result.Entries.Select(e => e.Amount).Should().Equal(7.50m, 7.50m, -2.50m, -2.50m);
        result.Total.Should().Be(10m);
    }

    [Fact]
    public void Uses_utc_for_offers_and_boundaries() =>
        Price(At("08:00").ToOffset(Hours(-5)), At("18:00").ToOffset(Hours(4))).Total.Should().Be(14);

    [Fact]
    public void Custom_settings_apply_independently_to_each_call()
    {
        var settings = new TariffSettings([Window(0, 10), Window(10, 24)], TimeSpan.Zero,
            7m, new EarlyBirdSettings(Hours(6), Hours(7), Hours(9), 2m));
        var calculator = new Calculator(settings, Calculator.DefaultRules);
        calculator.Calculate(At("06:00"), At("09:00")).Total.Should().Be(2);
        calculator.Calculate(At("09:59"), At("10:01")).Total.Should().Be(2.50m);
        calculator.Calculate(At("09:00"), At("09:21")).Total.Should().Be(2.50m);
        calculator.Calculate(At("07:00"), At("09:00")).Total.Should().Be(5);
        calculator.Calculate(At("07:00"), At("13:00")).Total.Should().Be(7);
    }

    [Fact]
    public void Offer_can_be_disabled()
    {
        var settings = new TariffSettings(TariffSettings.Default.Windows, TimeSpan.Zero, 20, null);
        new Calculator(settings, Calculator.DefaultRules).Calculate(At("08:00"), At("17:00")).Total.Should().Be(18);
    }
}
