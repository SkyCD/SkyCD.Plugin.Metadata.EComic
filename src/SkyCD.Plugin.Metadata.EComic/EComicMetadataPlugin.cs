using SkyCD.SDK.Capabilities.Properties;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Configuration;
using SkyCD.SDK.Capabilities.Media;
using SkyCD.Plugin.Metadata.EComic.Exceptions;
using SkyCD.Plugin.Metadata.EComic.Models;

namespace SkyCD.Plugin.Metadata.EComic;

/// <summary>
/// Publishes the ComicInfo metadata of cbz/cbr/cb7 archives: series, title, issue facts and, when the user
/// asked for it, the writer names as tag candidates and a preferred display name.
/// </summary>
/// <remarks>
/// Only values the document actually carries are published, so an absent field stays distinguishable from an
/// empty one. Disabling collection, an unreadable archive, a missing or malformed ComicInfo and an oversized
/// document all yield the same "no values" result instead of a failure, so a scan never stops on one comic.
/// The catalogued file name is never rewritten here; the preferred name travels as metadata and the host
/// decides how to present it.
/// </remarks>
public sealed class EComicMetadataPlugin : IMetadataGatherer, IPluginSettingsConsumer
{
    public string SourceId => OutputSchemaId;
    public string DisplayName => "E Comic Metadata";
    public MetadataGatheringScope Scopes => MetadataGatheringScope.File;
    public bool IsSupported(MetadataTarget target, MetadataGatheringInput input,
        IDictionary<string, object> properties) => input.FileName is not null;

    Task<MetadataGatheringResult> IMetadataGatherer.GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, CancellationToken cancellationToken) =>
        Task.FromResult(MetadataGatheringResult.Skip(SourceId));

    private const int ProviderPriority = 10;

    private readonly EComicPluginOptions options;
    private EComicSettings settings = EComicSettings.Default;

    public EComicMetadataPlugin()
        : this(EComicPluginOptions.Default)
    {
    }

    public EComicMetadataPlugin(EComicPluginOptions options)
    {
        this.options = options ?? throw new ArgumentNullException(nameof(options));
    }

    public string OutputSchemaId => EComicSchema.MetadataSchemaId;
    public int OutputSchemaVersion => EComicSchema.MetadataSchemaVersion;
    public IReadOnlyList<string> OutputPropertyKeys => EComicSchema.MetadataPropertyKeys;
    public IReadOnlyDictionary<string, string>? OutputUnits => null;
    public IReadOnlyList<string> SupportedExtensions => settings.CollectionEnabled ? settings.Extensions : [];
    public IReadOnlyList<string> SupportedContentTypes => settings.CollectionEnabled ? EComicSchema.ContentTypes : [];
    public int GatheringPriority => ProviderPriority;
    public bool IsOptIn => false;

    public void ApplySettings(IReadOnlyDictionary<string, string?> settings) =>
        this.settings = EComicSettings.From(settings);

    public async Task<MetadataGatheringResult> GatherAsync(MetadataTarget target,
        IDictionary<string, object> properties, MetadataGatheringInput input, CancellationToken cancellationToken)
    {
        if (!IsSupported(target, input, properties))
            return MetadataGatheringResult.Skip(SourceId);

        var current = settings;
        if (!current.CollectionEnabled)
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
            var information = await archive.ReadComicInfoAsync(options, cancellationToken).ConfigureAwait(false);
            input.Progress?.Report(new MediaProgress(0.8));

            WriteProperties(properties, information, archive.Container, current);
            input.Progress?.Report(new MediaProgress(1));
            return MetadataGatheringResult.Success(SourceId);
        }
    }

    /// <summary>
    /// Projects ComicInfo onto the published schema. Writer tags and the preferred name appear
    /// only while their user option is enabled, because the host applies exactly what was published.
    /// </summary>
    private static void WriteProperties(IDictionary<string, object> properties, ComicInfo information, string container, EComicSettings settings)
    {
        ArgumentNullException.ThrowIfNull(information);
        ArgumentNullException.ThrowIfNull(settings);

        properties[EComicSchema.Container] = container;

        AddText(properties, EComicSchema.Series, information.Series);
        AddText(properties, EComicSchema.Title, information.Title);
        AddText(properties, EComicSchema.Number, information.Number);
        AddText(properties, EComicSchema.Volume, information.Volume);
        if (settings.TagWriters)
        {
            AddText(properties, EComicSchema.Writer, information.Writer);
            AddText(properties, KnownPropertyKeys.Tags, information.Writer);
        }

        AddText(properties, EComicSchema.Publisher, information.Publisher);
        AddText(properties, EComicSchema.Genre, information.Genre);
        AddInteger(properties, EComicSchema.Year, information.Year);
        AddInteger(properties, EComicSchema.PageCount, information.PageCount);
        AddText(properties, EComicSchema.LanguageIso, information.LanguageIso);
        AddText(properties, EComicSchema.Summary, information.Summary);

        var preferred = settings.NameSource switch
        {
            EComicNameSource.Series => information.Series,
            EComicNameSource.Title => information.Title,
            _ => null
        };
        AddText(properties, KnownPropertyKeys.PreferredName, preferred);

    }

    private static void AddText(IDictionary<string, object> properties, string key, string? text)
    {
        if (!string.IsNullOrWhiteSpace(text))
        {
            properties[key] = text;
        }
    }

    private static void AddInteger(IDictionary<string, object> properties, string key, int? number)
    {
        if (number is > 0)
        {
            properties[key] = number.Value;
        }
    }
}
