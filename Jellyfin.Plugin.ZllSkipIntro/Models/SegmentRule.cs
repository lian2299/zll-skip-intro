namespace Jellyfin.Plugin.ZllSkipIntro.Models;

/// <summary>
/// Stores manually configured intro and outro timestamps for a library scope.
/// </summary>
public sealed class SegmentRule
{
    /// <summary>
    /// Gets or sets the stable rule identifier.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Gets or sets the scope type.
    /// </summary>
    public RuleScopeType ScopeType { get; set; }

    /// <summary>
    /// Gets or sets the Jellyfin item identifier of the series, season, or episode.
    /// </summary>
    public Guid ScopeId { get; set; }

    /// <summary>
    /// Gets or sets a display name retained for the management page.
    /// </summary>
    public string ScopeName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the intro rule state.
    /// </summary>
    public SegmentRuleState IntroState { get; set; } = SegmentRuleState.Inherit;

    /// <summary>
    /// Gets or sets the intro start time in seconds from the start of the episode.
    /// </summary>
    public double IntroStartSeconds { get; set; }

    /// <summary>
    /// Gets or sets the intro end time in seconds from the start of the episode.
    /// </summary>
    public double IntroEndSeconds { get; set; }

    /// <summary>
    /// Gets or sets the outro rule state.
    /// </summary>
    public SegmentRuleState OutroState { get; set; } = SegmentRuleState.Inherit;

    /// <summary>
    /// Gets or sets how <see cref="OutroStartSeconds"/> is interpreted.
    /// </summary>
    public OutroStartMode OutroStartMode { get; set; } = OutroStartMode.Absolute;

    /// <summary>
    /// Gets or sets the outro start in seconds, either absolute or measured from the end.
    /// </summary>
    public double OutroStartSeconds { get; set; }
}

