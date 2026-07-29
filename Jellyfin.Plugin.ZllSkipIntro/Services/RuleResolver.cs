using Jellyfin.Plugin.ZllSkipIntro.Models;

namespace Jellyfin.Plugin.ZllSkipIntro.Services;

/// <summary>
/// Resolves inherited manual rules for an episode.
/// </summary>
public sealed class RuleResolver
{
    /// <summary>
    /// Resolves the configured intro and outro for an episode.
    /// </summary>
    /// <param name="context">Episode identifiers and runtime.</param>
    /// <param name="rules">All configured rules.</param>
    /// <returns>Validated intro and outro ranges.</returns>
    public ResolvedEpisodeSegments Resolve(EpisodeRuleContext context, IReadOnlyCollection<SegmentRule> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);

        var orderedRules = GetApplicableRules(context, rules);
        return new ResolvedEpisodeSegments(
            ResolveIntro(orderedRules, context.RuntimeTicks),
            ResolveOutro(orderedRules, context.RuntimeTicks));
    }

    private static IReadOnlyList<SegmentRule> GetApplicableRules(
        EpisodeRuleContext context,
        IReadOnlyCollection<SegmentRule> rules)
    {
        var result = new List<SegmentRule>(3);
        AddMatchingRule(result, rules, RuleScopeType.Episode, context.EpisodeId);
        AddMatchingRule(result, rules, RuleScopeType.Season, context.SeasonId);
        AddMatchingRule(result, rules, RuleScopeType.Series, context.SeriesId);
        return result;
    }

    private static void AddMatchingRule(
        ICollection<SegmentRule> result,
        IEnumerable<SegmentRule> rules,
        RuleScopeType scopeType,
        Guid scopeId)
    {
        if (scopeId == Guid.Empty)
        {
            return;
        }

        var rule = rules.LastOrDefault(candidate =>
            candidate.ScopeType == scopeType && candidate.ScopeId == scopeId);
        if (rule is not null)
        {
            result.Add(rule);
        }
    }

    private static ResolvedSegmentRange? ResolveIntro(
        IEnumerable<SegmentRule> rules,
        long? runtimeTicks)
    {
        foreach (var rule in rules)
        {
            if (rule.IntroState == SegmentRuleState.Inherit)
            {
                continue;
            }

            if (rule.IntroState == SegmentRuleState.Disabled)
            {
                return null;
            }

            return CreateRange(rule.IntroStartSeconds, rule.IntroEndSeconds, runtimeTicks);
        }

        return null;
    }

    private static ResolvedSegmentRange? ResolveOutro(
        IEnumerable<SegmentRule> rules,
        long? runtimeTicks)
    {
        foreach (var rule in rules)
        {
            if (rule.OutroState == SegmentRuleState.Inherit)
            {
                continue;
            }

            if (rule.OutroState == SegmentRuleState.Disabled || runtimeTicks is null or <= 0)
            {
                return null;
            }

            var runtimeSeconds = TimeSpan.FromTicks(runtimeTicks.Value).TotalSeconds;
            var startSeconds = rule.OutroStartMode == OutroStartMode.FromEnd
                ? runtimeSeconds - rule.OutroStartSeconds
                : rule.OutroStartSeconds;

            return CreateRange(startSeconds, runtimeSeconds, runtimeTicks);
        }

        return null;
    }

    private static ResolvedSegmentRange? CreateRange(
        double startSeconds,
        double endSeconds,
        long? runtimeTicks)
    {
        if (!double.IsFinite(startSeconds)
            || !double.IsFinite(endSeconds)
            || startSeconds < 0
            || endSeconds <= startSeconds)
        {
            return null;
        }

        var startTicks = TimeSpan.FromSeconds(startSeconds).Ticks;
        var endTicks = TimeSpan.FromSeconds(endSeconds).Ticks;
        if (runtimeTicks is > 0 && endTicks > runtimeTicks.Value)
        {
            return null;
        }

        return new ResolvedSegmentRange(startTicks, endTicks);
    }
}

