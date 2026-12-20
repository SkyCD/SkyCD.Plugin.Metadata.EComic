using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using SkyCD.Plugin.Metadata.EComic.Configuration;
using SkyCD.Plugin.Metadata.EComic.Models;
using SkyCD.TestSupport;
using Xunit;

namespace SkyCD.Plugin.Metadata.EComic.Ui.Tests;

public sealed class ConfigurationViewTests
{
    [AvaloniaFact]
    public async Task AcceptReturnsTheEditedSetting()
    {
        var database = new InMemoryPluginSettingsStorage();
        var storage = database.GetSettingsCollection<EComicSettingsRecord, string>();
        var capability = new EComicConfigurationPlugin(database);
        using var page = await Assert.Single(capability.ConfigurationPages).Value.CreatePageAsync(TestContext.Current.CancellationToken);

        var view = Assert.IsAssignableFrom<UserControl>(page.Content);
        view.FindControl<TextBox>("ExtensionsTextBox")!.Text = ".cbz";
        Assert.True(page.IsChanged);
        Assert.True(await page.ValidateAsync(TestContext.Current.CancellationToken));
        await page.CommitAsync(TestContext.Current.CancellationToken);
        Assert.False(page.IsChanged);

        Assert.Equal(".cbz", storage.Get().Extensions);
    }
}
