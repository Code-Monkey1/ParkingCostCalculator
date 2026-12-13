namespace ParkingCalculator.Tests;

public class TariffSettingsTests
{
    [Fact]
    public void Sorts_and_copies_the_windows()
    {
        var windows = new List<TariffWindow> { Window(8, 24), Window(0, 8) };
        var settings = new TariffSettings(windows, TimeSpan.Zero, 10, null);
        windows.Clear();
        settings.Windows.Should().Equal(Window(0, 8), Window(8, 24));
    }

    [Fact]
    public void Requires_full_day_without_gaps_overlaps_or_empty_windows()
    {
        Reject();
        Reject(Window(1, 24));
        Reject(Window(0, 23));
        Reject(Window(0, 7), Window(8, 24));
        Reject(Window(0, 9), Window(8, 24));
        Reject(Window(0, 8), Window(8, 8), Window(8, 24));
        Reject(Window(0, 9), Window(9, 8), Window(8, 24));
        Reject(Window(0, 25));
    }

    [Fact]
    public void Requires_positive_increments_and_nonnegative_amounts()
    {
        var window = Window(0, 24);
        Reject(window with { Increment = TimeSpan.Zero });
        Reject(window with { Increment = Hours(-1) });
        Reject(window with { PricePerIncrement = -1 });
        Reject(window with { MaximumCharge = -1 });
        Assert.ThrowsAny<ArgumentException>(() => new TariffSettings([window], Hours(-1), 1, null));
        Assert.ThrowsAny<ArgumentException>(() => new TariffSettings([window], Hours(1), -1, null));
    }

    [Theory]
    [InlineData(-1, 9, 18, 14)]
    [InlineData(8, 8, 18, 14)]
    [InlineData(8, 9, 7, 14)]
    [InlineData(8, 9, 25, 14)]
    [InlineData(8, 9, 18, -1)]
    public void Rejects_invalid_offers(int start, int end, int exit, int maximum)
    {
        var offer = new EarlyBirdSettings(Hours(start), Hours(end), Hours(exit), maximum);
        Assert.ThrowsAny<ArgumentException>(() =>
            new TariffSettings([Window(0, 24)], TimeSpan.Zero, 20, offer));
    }

    private static void Reject(params TariffWindow[] windows) =>
        Assert.ThrowsAny<ArgumentException>(() => new TariffSettings(windows, TimeSpan.Zero, 20, null));
}
