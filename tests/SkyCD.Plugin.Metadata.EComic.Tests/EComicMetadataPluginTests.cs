using SkyCD.SDK.Capabilities.Properties;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.Media;
using Xunit;
using SkyCD.Plugin.Metadata.EComic.Models;
using SkyCD.TestSupport;

namespace SkyCD.Plugin.Metadata.EComic.Tests;

/// <summary>
/// Extraction behavior for the metadata capability: which ComicInfo values are published, how user options
/// gate role fields, and how missing, malformed, oversized or unreadable containers degrade.
/// </summary>
public sealed class EComicMetadataPluginTests
{
    [Fact]
    public async Task FullComicInfo_PublishesTypedValuesAndTheDetectedContainer()
    {
        var values = await EComicFixtures.ExtractMetadataAsync(EComicFixtures.ComicWithPage());

        Assert.Equal("zip", Assert.IsType<string>(values[EComicSchema.Container]));
        Assert.Equal("Saga", Assert.IsType<string>(values[EComicSchema.Series]));
        Assert.Equal("Chapter One", Assert.IsType<string>(values[EComicSchema.Title]));
        Assert.Equal("1", Assert.IsType<string>(values[EComicSchema.Number]));
        Assert.Equal("2012", Assert.IsType<string>(values[EComicSchema.Volume]));
        Assert.Equal("Image Comics", Assert.IsType<string>(values[EComicSchema.Publisher]));
        Assert.Equal("Science Fiction", Assert.IsType<string>(values[EComicSchema.Genre]));
        Assert.Equal(2012, Assert.IsType<int>(values[EComicSchema.Year]));
        Assert.Equal(22, Assert.IsType<int>(values[EComicSchema.PageCount]));
        Assert.Equal("en", Assert.IsType<string>(values[EComicSchema.LanguageIso]));
        Assert.StartsWith("A young family", Assert.IsType<string>(values[EComicSchema.Summary]), StringComparison.Ordinal);

        // Role fields stay unpublished while their option is off, even though they are declared.
        Assert.False(values.ContainsKey(EComicSchema.Writer));
        Assert.False(values.ContainsKey(KnownPropertyKeys.PreferredName));
    }

    [Fact]
    public void SchemaDeclaresThePropertiesTheHostApplies()
    {
        Assert.Contains(EComicSchema.Metadata.Fields, field => field.Key == KnownPropertyKeys.Tags);
        Assert.Contains(EComicSchema.Metadata.Fields, field => field.Key == KnownPropertyKeys.PreferredName);
    }

    [Fact]
    public async Task Writer_IsPublishedOnlyWhenWriterTagsAreEnabled()
    {
        var withoutTags = await EComicFixtures.ExtractMetadataAsync(
            EComicFixtures.ComicWithPage(), settings: EComicFixtures.Settings(tagWriters: false));
        Assert.DoesNotContain(EComicSchema.Writer, withoutTags.Keys);
        Assert.DoesNotContain(KnownPropertyKeys.Tags, withoutTags.Keys);

        var withTags = await EComicFixtures.ExtractMetadataAsync(
            EComicFixtures.ComicWithPage(), settings: EComicFixtures.Settings(tagWriters: true));
        Assert.Equal("Brian K. Vaughan, Fiona Staples",
            Assert.IsType<string>(withTags[EComicSchema.Writer]));
        Assert.Equal(withTags[EComicSchema.Writer], withTags[KnownPropertyKeys.Tags]);
    }

    [Theory]
    [InlineData(EComicNameSource.FileName, null)]
    [InlineData(EComicNameSource.Series, "Saga")]
    [InlineData(EComicNameSource.Title, "Chapter One")]
    public async Task PreferredName_FollowsTheConfiguredNameSource(EComicNameSource source, string? expected)
    {
        var result = await EComicFixtures.ExtractMetadataAsync(
            EComicFixtures.ComicWithPage(), settings: EComicFixtures.Settings(nameSource: source));

        var preferred = result.GetValueOrDefault(KnownPropertyKeys.PreferredName);
        Assert.Equal(expected, preferred as string);
    }

    [Fact]
    public async Task PreferredName_IsOmittedWhenTheSelectedValueIsMissing()
    {
        const string titleOnly = """
            <?xml version="1.0" encoding="utf-8"?>
            <ComicInfo><Title>Only A Title</Title></ComicInfo>
            """;

        var result = await EComicFixtures.ExtractMetadataAsync(
            EComicFixtures.ComicWithPage(titleOnly),
            settings: EComicFixtures.Settings(nameSource: EComicNameSource.Series));

        Assert.DoesNotContain(KnownPropertyKeys.PreferredName, result.Keys);
        Assert.Equal("Only A Title", Assert.IsType<string>(result[EComicSchema.Title]));
    }

    [Fact]
    public async Task MissingComicInfo_StillReportsTheContainer()
    {
        var result = await EComicFixtures.ExtractMetadataAsync(EComicFixtures.ComicWithPage(comicInfo: null));

        var value = Assert.Single(result);
        Assert.Equal(EComicSchema.Container, value.Key);
        Assert.Equal("zip", value.Value);
    }

    [Fact]
    public async Task MalformedComicInfo_ReadsAsEmptyInsteadOfFailing()
    {
        var result = await EComicFixtures.ExtractMetadataAsync(
            EComicFixtures.ComicWithPage("<ComicInfo><Series>Saga</Series>"));

        var value = Assert.Single(result);
        Assert.Equal(EComicSchema.Container, value.Key);
    }

    [Fact]
    public async Task OversizedComicInfo_IsIgnored()
    {
        var options = new EComicPluginOptions(maxComicInfoBytes: 16);
        var result = await EComicFixtures.ExtractMetadataAsync(
            EComicFixtures.ComicWithPage(), options: options);

        var value = Assert.Single(result);
        Assert.Equal(EComicSchema.Container, value.Key);
    }

    [Fact]
    public async Task LongerThanAllowedValues_AreTruncatedToTheFieldBound()
    {
        var options = new EComicPluginOptions(maxFieldCharacters: 8);
        var result = await EComicFixtures.ExtractMetadataAsync(
            EComicFixtures.ComicWithPage(), options: options);

        Assert.Equal("Chapter", Assert.IsType<string>(result[EComicSchema.Title]));
        Assert.Equal("Saga", Assert.IsType<string>(result[EComicSchema.Series]));
    }

    [Fact]
    public async Task DamagedArchive_YieldsNoValuesInsteadOfAFailure()
    {
        var result = await EComicFixtures.ExtractMetadataAsync("this is definitely not an archive"u8.ToArray());

        Assert.Empty(result);
    }

    [Fact]
    public async Task EmptySource_YieldsNoValues()
    {
        var result = await EComicFixtures.ExtractMetadataAsync([]);

        Assert.Empty(result);
    }

    [Fact]
    public async Task DisabledCollection_PublishesNothingAndClaimsNoExtensions()
    {
        var plugin = new EComicMetadataPlugin();
        plugin.ApplySettings(EComicFixtures.Settings(collectionEnabled: false).ToDictionary());

        Assert.Empty(plugin.Descriptor.Extensions);
        Assert.Empty(plugin.Descriptor.ContentTypes);

        var result = await EComicFixtures.GatherAsync(plugin, ".cbz", EComicFixtures.ComicWithPage(),
            CancellationToken.None);
        Assert.Empty(result);
    }

    [Fact]
    public void ConfiguredExtensions_AreClaimedExactly()
    {
        var plugin = new EComicMetadataPlugin();
        plugin.ApplySettings(EComicFixtures.Settings(extensions: "CBZ; .cb7 , cbz").ToDictionary());

        Assert.Equal([".cbz", ".cb7"], plugin.Descriptor.Extensions);
    }

    [Fact]
    public async Task PreCancelledExtraction_Throws()
    {
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => EComicFixtures.ExtractMetadataAsync(
            EComicFixtures.ComicWithPage(), cancellationToken: cancelled.Token));
    }
}
