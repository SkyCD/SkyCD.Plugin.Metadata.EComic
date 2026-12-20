using System.Threading;
using System.Threading.Tasks;
using SkyCD.Plugin.Metadata.EComic.Models;
using SkyCD.SDK.Capabilities.Configuration;
using SkyCD.SDK.Collections;
using SkyCD.SDK.Services;

namespace SkyCD.Plugin.Metadata.EComic.Configuration;

internal sealed class EComicOptionsPage(IPluginSettingsCollection<EComicSettingsRecord, string> storage,
    IUserInterfaceService? userInterface) : IPluginConfigurationPage
{
    public string Title => "eComic";
    public string Group => "Metadata";

    public Task OpenAsync(CancellationToken cancellationToken = default) =>
        userInterface?.AvailableConfigurationPages.TryGetValue("plugin:SkyCD.Plugin.EComic/ecomic.settings", out var page) == true
            ? page.OpenAsync(cancellationToken) : Task.CompletedTask;

    public Task<IPluginConfigurationPageInstance> CreatePageAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult<IPluginConfigurationPageInstance>(new Instance(storage));
    }

    private sealed class Instance : IPluginConfigurationPageInstance
    {
        private readonly IPluginSettingsCollection<EComicSettingsRecord, string> storage;
        private readonly EComicConfigurationEditor editor;
        private EComicSettingsRecord saved;
        private EComicConfigurationPage? view;

        internal Instance(IPluginSettingsCollection<EComicSettingsRecord, string> storage)
        {
            this.storage = storage;
            editor = new EComicConfigurationEditor(storage.Get().ToDictionary());
            saved = EComicSettingsRecord.From(editor.BuildSettings());
        }

        public object Content => view ??= new EComicConfigurationPage(editor);
        public bool IsChanged => saved != ReadSettings();
        public Task<bool> ValidateAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(true);
        }

        public Task CommitAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var current = ReadSettings();
            if (saved != current)
            {
                storage.Save(current);
                saved = current;
            }
            return Task.CompletedTask;
        }

        private EComicSettingsRecord ReadSettings()
        {
            view?.UpdateDraft();
            return EComicSettingsRecord.From(editor.BuildSettings());
        }
    }
}
