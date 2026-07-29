namespace Jellyfin.Plugin.ZllSkipIntro.Models;

/// <summary>
/// Controls whether a segment is inherited, configured, or disabled.
/// </summary>
public enum SegmentRuleState
{
    /// <summary>
    /// Resolve the segment from the next broader scope.
    /// </summary>
    Inherit,

    /// <summary>
    /// Use the timestamps stored on this rule.
    /// </summary>
    Enabled,

    /// <summary>
    /// Explicitly disable this segment for the scope.
    /// </summary>
    Disabled
}

