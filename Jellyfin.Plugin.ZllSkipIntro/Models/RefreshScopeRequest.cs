namespace Jellyfin.Plugin.ZllSkipIntro.Models;

/// <summary>
/// Requests an incremental media-segment refresh for one configured scope.
/// </summary>
public sealed class RefreshScopeRequest
{
    /// <summary>
    /// Gets or sets the scope type.
    /// </summary>
    public RuleScopeType ScopeType { get; set; }

    /// <summary>
    /// Gets or sets the Jellyfin item identifier of the scope.
    /// </summary>
    public Guid ScopeId { get; set; }
}

