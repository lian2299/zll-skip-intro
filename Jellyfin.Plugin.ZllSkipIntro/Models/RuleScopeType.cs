namespace Jellyfin.Plugin.ZllSkipIntro.Models;

/// <summary>
/// Defines the library level to which a segment rule applies.
/// </summary>
public enum RuleScopeType
{
    /// <summary>
    /// The rule applies to every episode in a series.
    /// </summary>
    Series,

    /// <summary>
    /// The rule applies to every episode in a season.
    /// </summary>
    Season,

    /// <summary>
    /// The rule applies to one episode.
    /// </summary>
    Episode
}

