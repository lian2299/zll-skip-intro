namespace Jellyfin.Plugin.ZllSkipIntro.Models;

/// <summary>
/// Defines how an outro start timestamp is interpreted.
/// </summary>
public enum OutroStartMode
{
    /// <summary>
    /// The value is measured from the start of the episode.
    /// </summary>
    Absolute,

    /// <summary>
    /// The value is the number of seconds before the episode ends.
    /// </summary>
    FromEnd
}

