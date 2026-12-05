using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using SkyCD.Plugin.Metadata.EComic.Configuration;
using SkyCD.SDK.Capabilities.Configuration;
using Xunit;

namespace SkyCD.Plugin.Metadata.EComic.Ui.Tests;

public sealed class ConfigurationViewTests
{
    [AvaloniaFact]
    public async Task AcceptReturnsTheEditedSetting()
    {
        var capability = new EComicConfigurationPlugin();
        using var page = await capability.CreatePageAsync(new PluginConfigurationRequest
        {
            ConfigurationId = Assert.Single(capability.Configurations).ConfigurationId
        }, TestContext.Current.CancellationToken);

        var view = Assert.IsAssignableFrom<UserControl>(page.Content);
        view.FindControl<TextBox>("ExtensionsTextBox")!.Text = ".cbz";
        var result = await page.AcceptAsync(TestContext.Current.CancellationToken);

        Assert.True(result.Success, result.Error);
        Assert.Equal(".cbz", result.Settings["extensions"]);
    }
}
