using DesignApp.Infrastructure.Ai.Fal;

namespace DesignApp.UnitTests.Ai;

/// <summary>What every fal.ai call shares.</summary>
public class FalCallsTests
{
    [Fact]
    public void A_short_description_is_left_as_it_is()
    {
        Assert.Equal("a sofa, grey", FalCalls.FitDescription("a sofa, grey"));
    }

    [Fact]
    public void A_long_description_is_cut_at_a_separator_within_what_fal_takes()
    {
        var modules = string.Join("; ", Enumerable.Range(1, 40).Select(n => $"module number {n} with a cabinet above"));

        var fitted = FalCalls.FitDescription(modules);

        Assert.True(fitted.Length <= 500);
        Assert.StartsWith("module number 1 with a cabinet above; module number 2", fitted, StringComparison.Ordinal);
        Assert.EndsWith("cabinet above", fitted, StringComparison.Ordinal);
    }

    [Fact]
    public void A_long_description_without_separators_is_cut_at_the_limit()
    {
        Assert.Equal(500, FalCalls.FitDescription(new string('a', 900)).Length);
    }
}
