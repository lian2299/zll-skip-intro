using Jellyfin.Plugin.ZllSkipIntro.Models;
using MediaBrowser.Model.Plugins;

namespace Jellyfin.Plugin.ZllSkipIntro.Configuration;

/// <summary>
/// ZLL Skip Intro configuration.
/// </summary>
public sealed class PluginConfiguration : BasePluginConfiguration
{
    /// <summary>
    /// Gets or sets all manually configured segment rules.
    /// </summary>
    public List<SegmentRule> Rules { get; set; } = [];
}

