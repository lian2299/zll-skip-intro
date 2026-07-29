using Jellyfin.Plugin.ZllSkipIntro.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

namespace Jellyfin.Plugin.ZllSkipIntro;

/// <summary>
/// Plugin entry point.
/// </summary>
public sealed class ZllSkipIntroPlugin : BasePlugin<PluginConfiguration>, IHasWebPages
{
    private static readonly Guid PluginId = new("44053513-f10a-447d-9fd4-3520c3802e87");

    /// <summary>
    /// Initializes a new instance of the <see cref="ZllSkipIntroPlugin"/> class.
    /// </summary>
    /// <param name="applicationPaths">Jellyfin application paths.</param>
    /// <param name="xmlSerializer">Jellyfin XML serializer.</param>
    public ZllSkipIntroPlugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer)
        : base(applicationPaths, xmlSerializer)
    {
        Instance = this;
    }

    /// <summary>
    /// Gets the active plugin instance.
    /// </summary>
    public static ZllSkipIntroPlugin? Instance { get; private set; }

    /// <inheritdoc />
    public override Guid Id => PluginId;

    /// <inheritdoc />
    public override string Name => "ZLL Skip Intro";

    /// <inheritdoc />
    public override string Description => "Manually configure shared intro and outro segments for TV series.";

    /// <inheritdoc />
    public IEnumerable<PluginPageInfo> GetPages()
    {
        return
        [
            new PluginPageInfo
            {
                Name = "ZLL Skip Intro",
                EmbeddedResourcePath = $"{GetType().Namespace}.Configuration.config.html"
            }
        ];
    }
}

