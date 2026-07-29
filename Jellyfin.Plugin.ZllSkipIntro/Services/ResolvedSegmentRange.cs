namespace Jellyfin.Plugin.ZllSkipIntro.Services;

/// <summary>
/// Represents a validated media segment range.
/// </summary>
/// <param name="StartTicks">Segment start in ticks.</param>
/// <param name="EndTicks">Segment end in ticks.</param>
public readonly record struct ResolvedSegmentRange(long StartTicks, long EndTicks);

