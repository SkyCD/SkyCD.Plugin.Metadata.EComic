using System.Collections.Generic;
using SkyCD.Plugin.Metadata.EComic.Models;
using SkyCD.SDK.UI.Configuration;
using SkyCD.SDK.Database.PluginData;
using SkyCD.SDK.UI;

namespace SkyCD.Plugin.Metadata.EComic.Configuration;

public sealed class EComicConfigurationPlugin : IPluginConfigurationCapability
{
    public EComicConfigurationPlugin(IPluginDatabaseService database, IUserInterfaceService? userInterface = null)
    {
        ConfigurationPages = new Dictionary<string, IPluginConfigurationPage>
        {
            ["ecomic.settings"] = new EComicOptionsPage(database.GetSettingsCollection<EComicSettingsRecord, string>(), userInterface)
        };
    }

    public IReadOnlyDictionary<string, IPluginConfigurationPage> ConfigurationPages { get; }
}
