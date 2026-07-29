using Jellyfin.Database.Implementations.Enums;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.MediaSegments;
using MediaBrowser.Model;
using MediaBrowser.Model.MediaSegments;

namespace Jellyfin.Plugin.ZllSkipIntro.Services;

/// <summary>
/// Publishes administrator-configured timestamps as Jellyfin media segments.
/// </summary>
public sealed class ManualMediaSegmentProvider : IMediaSegmentProvider
{
    /// <summary>
    /// The provider name used by Jellyfin to derive segment ownership.
    /// </summary>
    public const string ProviderName = "ZLL Skip Intro Provider";

    private readonly ILibraryManager _libraryManager;
    private readonly RuleResolver _ruleResolver;

    /// <summary>
    /// Initializes a new instance of the <see cref="ManualMediaSegmentProvider"/> class.
    /// </summary>
    /// <param name="libraryManager">Jellyfin library manager.</param>
    /// <param name="ruleResolver">Manual rule resolver.</param>
    public ManualMediaSegmentProvider(ILibraryManager libraryManager, RuleResolver ruleResolver)
    {
        _libraryManager = libraryManager;
        _ruleResolver = ruleResolver;
    }

    /// <inheritdoc />
    public string Name => ProviderName;

    /// <inheritdoc />
    public ValueTask<bool> Supports(BaseItem item) => new(item is Episode);

    /// <inheritdoc />
    public Task<IReadOnlyList<MediaSegmentDto>> GetMediaSegments(
        MediaSegmentGenerationRequest request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (_libraryManager.GetItemById(request.ItemId) is not Episode episode)
        {
            return Task.FromResult<IReadOnlyList<MediaSegmentDto>>([]);
        }

        var rules = ZllSkipIntroPlugin.Instance?.Configuration.Rules ?? [];
        var resolved = _ruleResolver.Resolve(
            new EpisodeRuleContext(
                episode.Id,
                episode.SeasonId,
                episode.SeriesId,
                episode.RunTimeTicks),
            rules);

        var segments = new List<MediaSegmentDto>(2);
        AddSegment(segments, episode.Id, MediaSegmentType.Intro, resolved.Intro);
        AddSegment(segments, episode.Id, MediaSegmentType.Outro, resolved.Outro);

        return Task.FromResult<IReadOnlyList<MediaSegmentDto>>(segments);
    }

    private static void AddSegment(
        ICollection<MediaSegmentDto> segments,
        Guid itemId,
        MediaSegmentType type,
        ResolvedSegmentRange? range)
    {
        if (range is null)
        {
            return;
        }

        segments.Add(new MediaSegmentDto
        {
            Id = Guid.NewGuid(),
            ItemId = itemId,
            Type = type,
            StartTicks = range.Value.StartTicks,
            EndTicks = range.Value.EndTicks
        });
    }
}
