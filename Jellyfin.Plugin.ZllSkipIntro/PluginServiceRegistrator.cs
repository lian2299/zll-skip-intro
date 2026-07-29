using Jellyfin.Plugin.ZllSkipIntro.Services;
using MediaBrowser.Controller;
using MediaBrowser.Controller.MediaSegments;
using MediaBrowser.Controller.Plugins;
using Microsoft.Extensions.DependencyInjection;

namespace Jellyfin.Plugin.ZllSkipIntro;

/// <summary>
/// Registers plugin services with Jellyfin.
/// </summary>
public sealed class PluginServiceRegistrator : IPluginServiceRegistrator
{
    /// <inheritdoc />
    public void RegisterServices(IServiceCollection serviceCollection, IServerApplicationHost applicationHost)
    {
        serviceCollection.AddSingleton<RuleResolver>();
        serviceCollection.AddSingleton<IMediaSegmentProvider, ManualMediaSegmentProvider>();
        serviceCollection.AddSingleton<SegmentRefreshService>();
    }
}

