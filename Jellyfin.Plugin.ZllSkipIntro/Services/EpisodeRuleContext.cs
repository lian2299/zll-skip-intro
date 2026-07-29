namespace Jellyfin.Plugin.ZllSkipIntro.Services;

/// <summary>
/// Contains the identifiers and runtime needed to resolve rules for one episode.
/// </summary>
/// <param name="EpisodeId">Episode item identifier.</param>
/// <param name="SeasonId">Season item identifier.</param>
/// <param name="SeriesId">Series item identifier.</param>
/// <param name="RuntimeTicks">Episode runtime in ticks.</param>
public readonly record struct EpisodeRuleContext(
    Guid EpisodeId,
    Guid SeasonId,
    Guid SeriesId,
    long? RuntimeTicks);

