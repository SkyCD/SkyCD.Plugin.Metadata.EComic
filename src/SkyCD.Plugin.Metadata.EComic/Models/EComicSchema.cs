using SkyCD.SDK.Capabilities.Properties;
using System.Collections.Generic;
using SkyCD.SDK.Capabilities.Media;

namespace SkyCD.Plugin.Metadata.EComic.Models;

/// <summary>
/// Stable schema identities, field keys and source types published by the eComic plugin. Field keys and
/// units are part of the cached-data contract: changing the meaning of a field requires a new schema
/// version, because the host keys stored results by schema id and version.
/// </summary>
public static class EComicSchema
{
    public const string MetadataSchemaId = "skycd.ecomic.metadata";
    public const int MetadataSchemaVersion = 1;

    public const string PreviewSchemaId = "skycd.ecomic.preview";
    public const int PreviewSchemaVersion = 2;

    /// <summary>The archive flavor detected from the bytes, for example <c>zip</c>, <c>rar</c> or <c>7z</c>.</summary>
    public const string Container = "Container";

    public const string Series = "Series";
    public const string Title = "Title";
    public const string Number = "Number";
    public const string Volume = "Volume";
    public const string Writer = "Writer";
    public const string Publisher = "Publisher";
    public const string Genre = "Genre";
    public const string Year = "Year";
    public const string PageCount = "PageCount";
    public const string LanguageIso = "LanguageISO";
    public const string Summary = "Summary";

    /// <summary>
    /// The name the catalog browser may show instead of the file name. It carries the series or title value
    /// the user selected, so switching the option never rewrites a catalogued file name.
    /// </summary>
    public const string PreferredName = MetadataPropertyNames.PreferredName;

    public static readonly IReadOnlyList<string> DefaultExtensions = [".cbz", ".cbr", ".cb7"];

    /// <summary>Comic-specific MIME types only; generic zip/rar/7z remain with the archive indexing plugins.</summary>
    public static readonly IReadOnlyList<string> ContentTypes =
    [
        "application/vnd.comicbook+zip",
        "application/vnd.comicbook+rar",
        "application/vnd.comicbook",
        "application/x-cbz",
        "application/x-cbr",
        "application/x-cb7"
    ];

    public static MediaMetadataSchema Metadata { get; } = new(MetadataSchemaId, MetadataSchemaVersion,
    [
        new MediaMetadataField(Container),
        new MediaMetadataField(Series),
        new MediaMetadataField(Title),
        new MediaMetadataField(Number),
        new MediaMetadataField(Volume),
        new MediaMetadataField(Writer),
        new MediaMetadataField(MetadataPropertyNames.Tags),
        new MediaMetadataField(Publisher),
        new MediaMetadataField(Genre),
        new MediaMetadataField(Year),
        new MediaMetadataField(PageCount),
        new MediaMetadataField(LanguageIso),
        new MediaMetadataField(Summary),
        new MediaMetadataField(PreferredName)
    ]);

    /// <summary>Preview results carry the cover image itself rather than values, so the schema is identity only.</summary>
    public static MediaMetadataSchema Preview { get; } = new(PreviewSchemaId, PreviewSchemaVersion, [new MediaMetadataField(KnownPropertyKeys.CoverImage)]);
}
