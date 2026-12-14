namespace ParkingCalculator.Tests;

public class BreakdownTests
{
    [Fact]
    public void Splits_at_midnight_and_excludes_exact_exit()
    {
        var segments = StaySegmenter.Split(At(23), At(8).AddDays(1), TariffSettings.Default).ToArray();
        segments.Should().HaveCount(2);
        segments[0].End.Should().Be(At(0).AddDays(1));
        segments[1].Start.Should().Be(segments[0].End);
        segments[1].End.Should().Be(At(8).AddDays(1));
        StaySegmenter.Split(At(8), At(8), TariffSettings.Default).Should().BeEmpty();
    }

    [Fact]
    public void Reports_independent_rounding_and_caps_in_order()
    {
        var entries = Price(At(7, 45), At(19, 15)).Breakdown.Entries;
        entries.Select(e => e.Amount).Should().Equal(2m, 60m, 4m, -42m, -4m);
        var charges = entries.Where(e => e.IsCharge).ToArray();
        charges.Select(c => c.Increments).Should().Equal(1L, 20L, 2L);
        charges[1].Segment!.Start.Should().Be(At(8));
        charges[1].Segment!.End.Should().Be(At(18));
        entries.Where(e => !e.IsCharge).Select(a => a.Reason).Should().Equal("Window cap", "Daily cap");
    }

    [Fact]
    public void Explains_offer_after_window_cap()
    {
        var breakdown = Price(At(8, 30), At(17)).Breakdown;
        breakdown.Entries.Select(e => e.Amount).Should().Equal(51m, -33m, -4m);
        var report = breakdown.ToString();
        report.Should().Contain("UTC").And.Contain("08:30").And.Contain("17:00");
        report.Should().Contain("17 × $3.00").And.Contain("30 min");
        report.Should().Contain("Window cap").And.Contain("Early bird").And.Contain("$14.00");
    }

    [Fact]
    public void Free_stay_has_only_a_grace_period_explanation()
    {
        var entries = Price(At(7, 55), At(8, 5)).Breakdown.Entries;
        Assert.Single(entries).Reason.Should().Be("Grace period");
    }

    [Fact]
    public void Executes_injected_rules_in_order_until_complete()
    {
        var calculator = new Calculator(TariffSettings.Default,
            [new Fee("First"), new Fee("Second"), new GracePeriodRule(), new Fee("Skipped")]);
        var entries = calculator.Calculate(At(12), At(12, 1)).Breakdown.Entries;
        entries.Select(e => e.Reason).Should().Equal("First", "Second", "Grace period");
    }

    [Fact]
    public void Each_rule_preserves_the_previous_context()
    {
        var before = new Capture();
        var after = new Capture();
        var calculator = new Calculator(TariffSettings.Default,
            [before, new StandardRateRule(), after, new WindowCapRule()]);

        var result = calculator.Calculate(At(9), At(17));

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
