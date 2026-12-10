using SkyCD.SDK.Capabilities.Properties;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Configuration;
using SkyCD.SDK.Capabilities.Media;
using SkyCD.Plugin.Imaging.Exceptions;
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
public sealed class EComicCoverPlugin : IMetadataGatherer, IPluginSettingsConsumer
{
    public string SourceId => Descriptor.Schema.Id;
    public string DisplayName => "Comic Thumbnail";
    public MetadataGatheringScope Scopes => MetadataGatheringScope.File;
    public MediaDescriptor FileDescriptor => Descriptor;

    public bool IsSupported(MetadataTarget target, MetadataGatheringInput input,
        IDictionary<string, object> properties) => input.FileName is not null;

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Skip(SourceId));

    private const int ProviderPriority = 10;
    private const string CoverContentType = "image/jpeg";

    private readonly EComicPluginOptions options;
    private EComicSettings settings = EComicSettings.Default;

    public EComicCoverPlugin()
        : this(EComicPluginOptions.Default)
    {
    }

    public EComicCoverPlugin(EComicPluginOptions options)
    {
        this.options = options ?? throw new ArgumentNullException(nameof(options));
    }

    public MediaDescriptor Descriptor
    {
        get
        {
            var current = settings;
            return current.CollectionEnabled && current.ExtractCovers
                ? new MediaDescriptor(current.Extensions, EComicSchema.ContentTypes, EComicSchema.Preview,
                    Priority: ProviderPriority)
                : new MediaDescriptor([], [], EComicSchema.Preview, Priority: ProviderPriority);
        }
    }

    public void ApplySettings(IReadOnlyDictionary<string, string?> settings) =>
        this.settings = EComicSettings.From(settings);

    public async Task<MetadataGatheringResult> GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, MetadataGatheringInput input, CancellationToken cancellationToken)
    {
        if (!IsSupported(target, input, properties))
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
            properties[KnownPropertyKeys.Thumbnail] = new MediaPreviewArtifact(CoverContentType, cover);
            return MetadataGatheringResult.Success(SourceId);
        }
    }
}
