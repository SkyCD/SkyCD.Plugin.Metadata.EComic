using System.Collections.Generic;
using System.Globalization;
using SkyCD.SDK.Database.Collections;

namespace SkyCD.Plugin.Metadata.EComic.Models;

public sealed record EComicSettingsRecord : IModel<string>
{
    public string Id => "settings";
    public bool CollectionEnabled { get; init; } = EComicSettings.Default.CollectionEnabled;
    public string NameSource { get; init; } = EComicSettings.Default.ToDictionary()[EComicSettings.NameSourceKey]!;
    public bool TagWriters { get; init; } = EComicSettings.Default.TagWriters;
    public bool ExtractCovers { get; init; } = EComicSettings.Default.ExtractCovers;
    public int CoverSize { get; init; } = EComicSettings.Default.CoverSize;
    public string Extensions { get; init; } = EComicSettings.Default.ToDictionary()[EComicSettings.ExtensionsKey]!;

    public IReadOnlyDictionary<string, string?> ToDictionary() => new Dictionary<string, string?>
    {
        [EComicSettings.CollectionEnabledKey] = CollectionEnabled.ToString(),
        [EComicSettings.NameSourceKey] = NameSource,
        [EComicSettings.TagWritersKey] = TagWriters.ToString(),
        [EComicSettings.ExtractCoversKey] = ExtractCovers.ToString(),
        [EComicSettings.CoverSizeKey] = CoverSize.ToString(CultureInfo.InvariantCulture),
        [EComicSettings.ExtensionsKey] = Extensions,
    };

    public static EComicSettingsRecord From(IReadOnlyDictionary<string, string?> values)
    {
        var normalized = EComicSettings.From(values);
        values = normalized.ToDictionary();
        return new EComicSettingsRecord
        {
            CollectionEnabled = normalized.CollectionEnabled,
            NameSource = values[EComicSettings.NameSourceKey]!,
            TagWriters = normalized.TagWriters,
            ExtractCovers = normalized.ExtractCovers,
            CoverSize = normalized.CoverSize,
            Extensions = values[EComicSettings.ExtensionsKey]!,
        };
    }
}
