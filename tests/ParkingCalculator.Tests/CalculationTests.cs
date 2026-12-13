global using ParkingCostCalculator;
global using AwesomeAssertions;
global using static ParkingCalculator.Tests.Fixture;

namespace ParkingCalculator.Tests;

internal static class Fixture
{
    public static DateTimeOffset At(int hour, int minute = 0) =>
        new(2026, 12, 25, hour, minute, 0, TimeSpan.Zero);

    public static TimeSpan Hours(int hours) => TimeSpan.FromHours(hours);

    public static TariffWindow Window(int start, int end) =>
        new(Hours(start), Hours(end), TimeSpan.FromMinutes(20), 1.25m, 5m);

    public static CalculationResult Price(DateTimeOffset entry, DateTimeOffset exit) =>
        new Calculator(TariffSettings.Default).Calculate(entry, exit);
}

public class CalculationTests
{
    [Theory]
    [InlineData(12, 0, 12, 15, 0, 0)]
    [InlineData(12, 0, 12, 16, 0, 3)]
    [InlineData(7, 45, 8, 15, 0, 5)]
    [InlineData(8, 30, 17, 0, 0, 14)]
    [InlineData(8, 0, 21, 0, 0, 20)]
    [InlineData(23, 30, 0, 30, 1, 4)]
    [InlineData(12, 0, 12, 0, 0, 0)]
    [InlineData(7, 55, 8, 5, 0, 0)]
    [InlineData(7, 50, 8, 10, 0, 5)]
    [InlineData(17, 30, 18, 0, 0, 3)]
    [InlineData(17, 30, 18, 1, 0, 5)]
    [InlineData(8, 0, 18, 0, 0, 14)]
    [InlineData(8, 59, 18, 0, 0, 14)]
    [InlineData(9, 0, 18, 0, 0, 18)]
    [InlineData(8, 0, 18, 1, 0, 20)]
    [InlineData(8, 30, 9, 0, 0, 3)]
    [InlineData(0, 0, 0, 0, 1, 20)]
    [InlineData(0, 0, 0, 0, 2, 40)]
    [InlineData(8, 30, 9, 0, 1, 32)]
    [InlineData(0, 0, 8, 0, 0, 6)]
    [InlineData(18, 0, 0, 0, 1, 6)]
    public void Calculates_stay(int h, int m, int endHour, int endMinute, int days, int expected)
    {
        var result = Price(At(h, m), At(endHour, endMinute).AddDays(days));
        result.Total.Should().Be(expected);
        result.Breakdown.Entries.Sum(e => e.Amount).Should().Be(result.Total);
    }

    [Fact]
    public void One_tick_past_a_boundary_matters()
    {
        Price(At(12), At(12, 15).AddTicks(1)).Total.Should().Be(3);
        Price(At(12), At(12, 30)).Total.Should().Be(3);
        Price(At(12), At(12, 30).AddTicks(1)).Total.Should().Be(6);
        Price(At(8), At(18).AddTicks(1)).Total.Should().Be(20);
    }

    [Fact]
    public void Rejects_reversed_stay() =>
        Assert.Throws<ArgumentException>(() => Price(At(12), At(11)));

    [Fact]
    public void Uses_utc_for_offers_and_boundaries() =>
        Price(At(8).ToOffset(Hours(-5)), At(18).ToOffset(Hours(4))).Total.Should().Be(14);

    [Fact]
    public void Custom_settings_apply_independently_to_each_call()
    {
        var settings = new TariffSettings([Window(0, 10), Window(10, 24)], TimeSpan.Zero,
            7m, new EarlyBirdSettings(Hours(6), Hours(7), Hours(9), 2m));
        var calculator = new Calculator(settings);
        calculator.Calculate(At(6), At(9)).Total.Should().Be(2);
        calculator.Calculate(At(9, 59), At(10, 1)).Total.Should().Be(2.50m);
        calculator.Calculate(At(9), At(9, 21)).Total.Should().Be(2.50m);
        calculator.Calculate(At(7), At(9)).Total.Should().Be(5);
        calculator.Calculate(At(7), At(13)).Total.Should().Be(7);
    }

    [Fact]
    public void Offer_can_be_disabled()
    {
        var settings = new TariffSettings(TariffSettings.Default.Windows, TimeSpan.Zero, 20, null);
        new Calculator(settings).Calculate(At(8), At(17)).Total.Should().Be(18);
    }
}
