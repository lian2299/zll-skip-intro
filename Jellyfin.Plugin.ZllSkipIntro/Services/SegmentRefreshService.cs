using Jellyfin.Data.Enums;
using Jellyfin.Plugin.ZllSkipIntro.Models;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.MediaSegments;
using MediaBrowser.Model.Configuration;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.ZllSkipIntro.Services;

/// <summary>
/// Refreshes native media segments for episodes affected by a rule change.
/// </summary>
public sealed partial class SegmentRefreshService
{
    private readonly ILibraryManager _libraryManager;
    private readonly IMediaSegmentManager _mediaSegmentManager;
    private readonly ILogger<SegmentRefreshService> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="SegmentRefreshService"/> class.
    /// </summary>
    /// <param name="libraryManager">Jellyfin library manager.</param>
    /// <param name="mediaSegmentManager">Jellyfin media segment manager.</param>
    /// <param name="logger">Logger.</param>
    public SegmentRefreshService(
        ILibraryManager libraryManager,
        IMediaSegmentManager mediaSegmentManager,
        ILogger<SegmentRefreshService> logger)
    {
        _libraryManager = libraryManager;
        _mediaSegmentManager = mediaSegmentManager;
        _logger = logger;
    }

    /// <summary>
    /// Refreshes every real episode covered by the supplied scope.
    /// </summary>
    /// <param name="request">Scope to refresh.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Refresh counts and failed item identifiers.</returns>
    public async Task<RefreshScopeResult> RefreshAsync(
        RefreshScopeRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var episodes = GetEpisodes(request);
        var failedIds = new List<Guid>();
        var refreshedCount = 0;

        foreach (var episode in episodes)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                var disabledProviders = _mediaSegmentManager
                    .GetSupportedProviders(episode)
                    .Where(provider => !string.Equals(
                        provider.Name,
                        ManualMediaSegmentProvider.ProviderName,
                        StringComparison.Ordinal))
                    .Select(provider => provider.Id)
                    .ToArray();
                var libraryOptions = new LibraryOptions
                {
                    DisabledMediaSegmentProviders = disabledProviders,
                    MediaSegmentProviderOrder = [ManualMediaSegmentProvider.ProviderName]
                };

                await _mediaSegmentManager
                    .RunSegmentPluginProviders(
                        episode,
                        libraryOptions,
                        forceOverwrite: false,
                        cancellationToken)
                    .ConfigureAwait(false);
                refreshedCount++;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                failedIds.Add(episode.Id);
                LogRefreshFailed(_logger, ex, episode.Id);
            }
        }

        return new RefreshScopeResult(refreshedCount, failedIds);
    }

    private IReadOnlyList<Episode> GetEpisodes(RefreshScopeRequest request)
    {
        if (request.ScopeId == Guid.Empty)
        {
            return [];
        }

        var scopeItem = _libraryManager.GetItemById(request.ScopeId);
        if (request.ScopeType == RuleScopeType.Episode)
        {
            return scopeItem is Episode episode ? [episode] : [];
        }

        if (request.ScopeType == RuleScopeType.Season && scopeItem is not Season)
        {
            return [];
        }

        if (request.ScopeType == RuleScopeType.Series && scopeItem is not Series)
        {
            return [];
        }

        var query = new InternalItemsQuery
        {
            ParentId = request.ScopeId,
            IncludeItemTypes = [BaseItemKind.Episode],
            Recursive = request.ScopeType == RuleScopeType.Series,
            IsVirtualItem = false
        };

        return _libraryManager
            .GetItemList(query, false)
            .OfType<Episode>()
            .DistinctBy(item => item.Id)
            .ToList();
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Failed to refresh ZLL Skip Intro segments for episode {EpisodeId}")]
    private static partial void LogRefreshFailed(ILogger logger, Exception exception, Guid episodeId);
}
