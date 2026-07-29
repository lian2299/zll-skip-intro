namespace Jellyfin.Plugin.ZllSkipIntro.Services;

/// <summary>
/// Contains the resolved intro and outro for an episode.
/// </summary>
/// <param name="Intro">Resolved intro, or null when none applies.</param>
/// <param name="Outro">Resolved outro, or null when none applies.</param>
public readonly record struct ResolvedEpisodeSegments(
    ResolvedSegmentRange? Intro,
    ResolvedSegmentRange? Outro);

