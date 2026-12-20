using SkyCD.SDK.Properties;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Collections;
using SkyCD.SDK.Services;
using SkyCD.SDK.Capabilities.Media;
using SkyCD.Media.Imaging.Exceptions;
using SkyCD.Plugin.Metadata.EComic.Exceptions;
using SkyCD.Plugin.Metadata.EComic.Export;
using SkyCD.Plugin.Metadata.EComic.Models;

namespace SkyCD.Plugin.Metadata.EComic;

/// <summary>
/// Publishes the first page of a comic archive as a bounded JPEG thumbnail. The descriptor is marked as an
/// index-time preview, so the indexing pass stores the thumbnail next to the extracted metadata and the browser
/// can show artwork without a second request.
/// </summary>
/// <remarks>
/// A missing first page, an unreadable page, a page above the size or pixel bound and a disabled option all
/// yield an empty artifact list, which is the explicit "no thumbnail" state. Extraction of metadata is never
/// affected by a thumbnail failure.
/// </remarks>
public sealed class EComicCoverPlugin : IMetadataGatherer, IDisposable
{
    public string SourceId => EComicSchema.PreviewSchemaId;
    public string DisplayName => "Comic Thumbnail";
    public bool IsSupported(MetadataGatheringInput input) =>
        input.MatchesFile(SupportedExtensions, SupportedContentTypes);

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Skip(SourceId));

    private const int ProviderPriority = 10;
    private const string CoverContentType = "image/jpeg";

    private readonly EComicPluginOptions options;
    private volatile EComicSettings settings = EComicSettings.Default;
    private readonly IPluginSettingsCollection<EComicSettingsRecord, string>? storedSettings;

    public EComicCoverPlugin(IPluginDatabaseService? database = null)
        : this(EComicPluginOptions.Default)
    {
        if (database is not null)
        {
            storedSettings = database.GetSettingsCollection<EComicSettingsRecord, string>();
            OnSettingsChanged(this, storedSettings.Get());
            storedSettings.Changed += OnSettingsChanged;
        }
    }

    public EComicCoverPlugin(EComicPluginOptions options)
    {
        this.options = options ?? throw new ArgumentNullException(nameof(options));
    }

    public IReadOnlyList<string> SupportedExtensions => settings.CollectionEnabled && settings.ExtractCovers ? settings.Extensions : [];
    public IReadOnlyList<string> SupportedContentTypes => settings.CollectionEnabled && settings.ExtractCovers ? EComicSchema.ContentTypes : [];
    public int GatheringPriority => ProviderPriority;
    public bool IsOptIn => false;

    public void ApplySettings(IReadOnlyDictionary<string, string?> settings) =>
        this.settings = EComicSettings.From(settings);

    private void OnSettingsChanged(object? sender, EComicSettingsRecord value) => ApplySettings(value.ToDictionary());

    public void Dispose()
    {
        if (storedSettings is not null) storedSettings.Changed -= OnSettingsChanged;
    }

    public async Task<MetadataGatheringResult> GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, MetadataGatheringInput input, CancellationToken cancellationToken)
    {
        if (!IsSupported(input))
            return MetadataGatheringResult.Skip(SourceId);

        var current = settings;
        if (!current.CollectionEnabled || !current.ExtractCovers)
        {
            input.Progress?.Report(new MediaProgress(1));
            return MetadataGatheringResult.Skip(SourceId);
        }

        EComicArchive archive;
        try
        {
            archive = EComicArchive.Open(input.Stream, options, cancellationToken);
        }
        catch (EComicArchiveException)
        {
            input.Progress?.Report(new MediaProgress(1));
            return MetadataGatheringResult.Skip(SourceId);
        }

        using (archive)
        {
            input.Progress?.Report(new MediaProgress(0.3));
            var page = await archive.ReadFirstPageAsync(options, cancellationToken).ConfigureAwait(false);
            input.Progress?.Report(new MediaProgress(0.7));
            if (page is null)
            {
                input.Progress?.Report(new MediaProgress(1));
                return MetadataGatheringResult.Skip(SourceId);
            }

            byte[] cover;
            try
            {
                cover = EComicCoverRenderer.Render(page, current.CoverSize, options, cancellationToken);
            }
            catch (Exception exception) when (exception is EComicCoverException or ImageRenderingException)
            {
                input.Progress?.Report(new MediaProgress(1));
                return MetadataGatheringResult.Skip(SourceId);
            }

            input.Progress?.Report(new MediaProgress(1));
            properties[KnownPropertyKeys.Thumbnail] = cover;
            return MetadataGatheringResult.Success(SourceId);
        }
    }
}
