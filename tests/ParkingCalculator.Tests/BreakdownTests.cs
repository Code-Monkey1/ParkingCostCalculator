namespace ParkingCalculator.Tests;

public class BreakdownTests
{
    [Fact]
    public void Reports_independent_rounding_and_caps_in_order()
    {
        var entries = Price(At("07:45"), At("19:15")).Entries;
        entries.Select(e => e.Amount).Should().Equal(2m, 60m, 4m, -42m, -4m);
        var charges = entries.OfType<ChargeEntry>().ToArray();
        charges.Select(c => c.Increments).Should().Equal(1L, 20L, 2L);
        charges[1].Segment.Start.Should().Be(At("08:00"));
        charges[1].Segment.End.Should().Be(At("18:00"));

        var windowCap = Assert.IsType<SegmentAdjustmentEntry>(entries[3]);
        windowCap.Reason.Should().Be("Window cap");
        windowCap.Segment.Should().Be(charges[1].Segment);

        var dailyCap = Assert.IsType<DailyAdjustmentEntry>(entries[4]);
        dailyCap.Reason.Should().Be("Daily cap");
        dailyCap.Day.Should().Be(charges[1].Day);
    }

    [Fact]
    public void Explains_offer_after_window_cap()
    {
        var breakdown = Price(At("08:30"), At("17:00"));
        breakdown.Entries.Select(e => e.Amount).Should().Equal(51m, -33m, -4m);
        var report = breakdown.ToString();
        report.Should().Contain("UTC").And.Contain("08:30").And.Contain("17:00");
        report.Should().Contain("17 × $3.00").And.Contain("30 min");
        report.Should().Contain("Window cap").And.Contain("Early bird").And.Contain("$14.00");
    }

    [Fact]
    public void Free_stay_has_only_a_grace_period_explanation()
    {
        var entries = Price(At("07:55"), At("08:05")).Entries;
        Assert.Single(entries).Reason.Should().Be("Grace period");
    }

    [Fact]
    public void Executes_injected_rules_in_order_until_complete()
    {
        var calculator = new Calculator(TariffSettings.Default,
            [new Fee("First"), new Fee("Second"), new GracePeriodRule(), new Fee("Skipped")]);
        var entries = calculator.Calculate(At("12:00"), At("12:01")).Entries;
        entries.Select(e => e.Reason).Should().Equal("First", "Second", "Grace period");
    }

    [Fact]
    public void Each_rule_preserves_the_previous_context()
    {
        var before = new Capture();
        var after = new Capture();
        var calculator = new Calculator(TariffSettings.Default,
            [before, new StandardRateRule(), after, new WindowCapRule()]);

        var result = calculator.Calculate(At("09:00"), At("17:00"));

        before.Snapshot.Entries.Should().BeEmpty();
        after.Snapshot.Total.Should().Be(48m);
        result.Total.Should().Be(18m);
    }

    private sealed class Capture : IParkingRule
    {
        public CalculationContext Snapshot { get; private set; } = null!;

        public CalculationContext Apply(CalculationContext context)
        {
            Snapshot = context;
            return context;
        }
    }

    private sealed class Fee(string name) : IParkingRule
    {
        public CalculationContext Apply(CalculationContext context) => context.Adjust(name, 1m);
    }
}
