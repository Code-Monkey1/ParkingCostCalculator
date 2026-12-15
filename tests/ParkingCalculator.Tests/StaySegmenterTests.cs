namespace ParkingCalculator.Tests;

public class StaySegmenterTests
{
    [Fact]
    public void Splits_at_the_morning_tariff_boundary()
    {
        var settings = TariffSettings.Default;
        var segments = StaySegmenter.Split(At("07:45"), At("08:15"), TariffSettings.Default);

        segments.Should().Equal(
            new ParkingSegment(At("07:45"), At("08:00"), settings.Windows[0]),
            new ParkingSegment(At("08:00"), At("08:15"), settings.Windows[1]));
    }

    [Fact]
    public void Splits_at_midnight_and_stops_at_the_exit_boundary()
    {
        var settings = TariffSettings.Default;
        var midnight = At("00:00").AddDays(1);
        var exit = At("08:00").AddDays(1);
        var segments = StaySegmenter.Split(At("23:30"), exit, settings);

        segments.Should().Equal(
            new ParkingSegment(At("23:30"), midnight, settings.Windows[2]),
            new ParkingSegment(midnight, exit, settings.Windows[0]));
    }

    [Fact]
    public void Same_entry_and_exit_produce_no_segments()
    {
        var time = At("08:00");

        StaySegmenter.Split(time, time, TariffSettings.Default).Should().BeEmpty();
    }
}
