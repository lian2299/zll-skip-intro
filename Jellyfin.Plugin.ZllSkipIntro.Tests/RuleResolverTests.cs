using Jellyfin.Plugin.ZllSkipIntro.Models;
using Jellyfin.Plugin.ZllSkipIntro.Services;
using Xunit;

namespace Jellyfin.Plugin.ZllSkipIntro.Tests;

/// <summary>
/// Tests scope inheritance and timestamp validation.
/// </summary>
public sealed class RuleResolverTests
{
    private static readonly Guid SeriesId = Guid.NewGuid();
    private static readonly Guid SeasonId = Guid.NewGuid();
    private static readonly Guid EpisodeId = Guid.NewGuid();
    private static readonly long RuntimeTicks = TimeSpan.FromMinutes(45).Ticks;
    private readonly RuleResolver _resolver = new();

    /// <summary>
    /// A series rule applies to an episode.
    /// </summary>
    [Fact]
    public void Resolve_UsesSeriesRule()
    {
        var rules = new[]
        {
            new SegmentRule
            {
                ScopeType = RuleScopeType.Series,
                ScopeId = SeriesId,
                IntroState = SegmentRuleState.Enabled,
                IntroStartSeconds = 0,
                IntroEndSeconds = 90,
                OutroState = SegmentRuleState.Enabled,
                OutroStartMode = OutroStartMode.FromEnd,
                OutroStartSeconds = 120
            }
        };

        var result = _resolver.Resolve(CreateContext(), rules);

        Assert.Equal(TimeSpan.FromSeconds(90).Ticks, result.Intro?.EndTicks);
        Assert.Equal(RuntimeTicks - TimeSpan.FromSeconds(120).Ticks, result.Outro?.StartTicks);
        Assert.Equal(RuntimeTicks, result.Outro?.EndTicks);
    }

    /// <summary>
    /// A season can override only the intro while inheriting the series outro.
    /// </summary>
    [Fact]
    public void Resolve_InheritsEachSegmentIndependently()
    {
        var rules = new[]
        {
            new SegmentRule
            {
                ScopeType = RuleScopeType.Series,
                ScopeId = SeriesId,
                IntroState = SegmentRuleState.Enabled,
                IntroEndSeconds = 90,
                OutroState = SegmentRuleState.Enabled,
                OutroStartMode = OutroStartMode.FromEnd,
                OutroStartSeconds = 120
            },
            new SegmentRule
            {
                ScopeType = RuleScopeType.Season,
                ScopeId = SeasonId,
                IntroState = SegmentRuleState.Enabled,
                IntroStartSeconds = 15,
                IntroEndSeconds = 75,
                OutroState = SegmentRuleState.Inherit
            }
        };

        var result = _resolver.Resolve(CreateContext(), rules);

        Assert.Equal(TimeSpan.FromSeconds(15).Ticks, result.Intro?.StartTicks);
        Assert.Equal(TimeSpan.FromSeconds(75).Ticks, result.Intro?.EndTicks);
        Assert.Equal(RuntimeTicks - TimeSpan.FromSeconds(120).Ticks, result.Outro?.StartTicks);
    }

    /// <summary>
    /// An episode can explicitly disable a segment inherited from the series.
    /// </summary>
    [Fact]
    public void Resolve_EpisodeCanDisableInheritedIntro()
    {
        var rules = new[]
        {
            new SegmentRule
            {
                ScopeType = RuleScopeType.Series,
                ScopeId = SeriesId,
                IntroState = SegmentRuleState.Enabled,
                IntroEndSeconds = 90
            },
            new SegmentRule
            {
                ScopeType = RuleScopeType.Episode,
                ScopeId = EpisodeId,
                IntroState = SegmentRuleState.Disabled
            }
        };

        var result = _resolver.Resolve(CreateContext(), rules);

        Assert.Null(result.Intro);
    }

    /// <summary>
    /// Invalid ranges are not published to Jellyfin.
    /// </summary>
    [Fact]
    public void Resolve_RejectsRangeOutsideRuntime()
    {
        var rules = new[]
        {
            new SegmentRule
            {
                ScopeType = RuleScopeType.Series,
                ScopeId = SeriesId,
                IntroState = SegmentRuleState.Enabled,
                IntroStartSeconds = 0,
                IntroEndSeconds = TimeSpan.FromHours(1).TotalSeconds
            }
        };

        var result = _resolver.Resolve(CreateContext(), rules);

        Assert.Null(result.Intro);
    }

    private static EpisodeRuleContext CreateContext()
        => new(EpisodeId, SeasonId, SeriesId, RuntimeTicks);
}
