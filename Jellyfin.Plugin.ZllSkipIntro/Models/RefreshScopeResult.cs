namespace Jellyfin.Plugin.ZllSkipIntro.Models;

/// <summary>
/// Describes the result of an incremental media-segment refresh.
/// </summary>
/// <param name="RefreshedCount">Number of episodes refreshed successfully.</param>
/// <param name="FailedItemIds">Episode identifiers that failed to refresh.</param>
public sealed record RefreshScopeResult(int RefreshedCount, IReadOnlyList<Guid> FailedItemIds);

