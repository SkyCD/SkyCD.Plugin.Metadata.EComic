[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.Metadata.EComic?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.Metadata.EComic?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.EComic/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.Metadata.EComic/nuget.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.EComic/actions/workflows/nuget.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.Metadata.EComic/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Metadata.EComic/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# eComic Metadata and Covers

Comic archives often carry their own details. Inside a `.cbz`, `.cbr` or `.cb7` file there is usually a small
text file named `ComicInfo.xml`, written by comic reading software, that holds the series, the issue number,
the writer, the publisher, the year and a short summary (the field list is described by the
[ComicInfo specification](https://anansi-project.github.io/docs/comicinfo/intro)). This plugin reads that
file while SkyCD scans your collection and keeps the values on the catalog entry, so you can search your
comics by series, writer or year rather than by file name. It can also store the first page of each archive
as a cover image, and it can show the series or the title in place of the file name in the browser. Everything
is read from the archive on your own disk: nothing is looked up online and no comic file is changed.

![The eComic page in SkyCD Options, with collection, display name, writer tag, thumbnail and extension settings](.github/images/SkyCD.Plugin.Metadata.EComic-options.png)

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "eComic Metadata and Covers" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.Metadata.EComic.<version>.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.Metadata.EComic/releases).
2. A `.nupkg` file is a ZIP archive: extract it and copy the plugin files from its `lib/` folder into a new
   folder under your SkyCD plugin folder (set under **Options → Plugins → Plugin folder**).
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

Every release also feeds the marketplace:
[plugins.json manifest](https://skycd.github.io/SkyCD.Plugin.Metadata.EComic/plugins.json) and
[NuGet service index](https://skycd.github.io/SkyCD.Plugin.Metadata.EComic/index.json).

## Usage

1. Install the plugin, and leave **Options → Events → When new item found → Include metadata** checked (it is
   on by default). That switch is what asks SkyCD to read details out of each file it finds.
2. Add the folder that holds your comics: **Add To List → From Folder**, or drop the folder onto the SkyCD
   window. SkyCD opens each comic archive and reads the `ComicInfo.xml` inside it.
3. A file such as `Sandman 001.cbz` whose `ComicInfo.xml` carries `Series: Sandman`, `Number: 1`,
   `Title: Lessons`, `Writer: Neil Gaiman`, `Publisher: DC Comics` and `Year: 1989` arrives in the catalog
   with those values on the entry. Open the entry with **Alt+Enter** and the properties list shows
   `Series: Sandman`, `Number: 1`, `Title: Lessons`, `Writer: Neil Gaiman`, `Publisher: DC Comics`,
   `Year: 1989`, and `Container: zip`, the archive flavour detected from the file itself.
4. A comic whose archive has no `ComicInfo.xml` contributes nothing but that container value; the plugin does
   not guess a series or an issue number from the file name. Fields the file leaves out are simply absent, so
   a short list means "the comic never said", not "the value is empty".
5. A damaged, encrypted or empty archive is skipped without stopping the scan, and the rest of the folder is
   indexed as usual.

## Configuration

**Options → Metadata → eComic** holds the settings; **Save** applies them, and a later scan picks up the new
values because a changed setting marks the values SkyCD already recorded as outdated.

- **Collect eComic metadata while indexing** (on by default): the master switch. Switched off, the plugin
  claims no file types at all and neither the details nor the cover is read.
- **Use in place of the file name**: *File name* (default) leaves the browser as it is. *Series* or *Title*
  shows that value from `ComicInfo.xml` instead, falling back to the file name when the comic does not carry
  it. The name stored in the catalog never changes, so renaming, merging and deleting keep working on the
  real name.
- **Create tags for writers** (off by default): each writer named in `ComicInfo.xml` becomes a tag on the
  entry. Entries you already tagged by hand are left alone.
- **Generate a first-page thumbnail while indexing** (off by default): stores the first page of the archive
  as a cover image, which the catalog then shows instead of a generic icon.
- **Thumbnail size (longest edge, pixels)**: between 64 and 2048, default 720. A page smaller than the
  setting is kept as it is; a larger one is scaled down.
- **Supported extensions (semicolon separated)**: `.cbz;.cbr;.cb7` by default. Add or replace entries to hand
  other archive types to this plugin. Leaving plain `.zip`, `.rar` and `.7z` out keeps those files with the
  general archive plugins.

## Supported formats

[CBZ, CBR and CB7 comic archives](https://en.wikipedia.org/wiki/Comic_book_archive), limited to the extension
list in the plugin settings. Covers are written as JPEG.

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.Metadata.EComic/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: install the current .NET SDK (the version this repository pins is in `global.json`). The
  plugin builds from the published `SkyCD.SDK`, `SkyCD.UI.Components` and `SkyCD.Media.Imaging` packages, so
  no SkyCD checkout is needed; restore requires access to the SkyCD GitHub Packages feed configured in
  `NuGet.Config`. Keep the versions in `Directory.Build.props` and in the project files aligned with SkyCD
  `main`.
- Build and test:
  `dotnet build src/SkyCD.Plugin.Metadata.EComic/SkyCD.Plugin.Metadata.EComic.csproj -c Release` and
  `dotnet test tests/SkyCD.Plugin.Metadata.EComic.Tests/SkyCD.Plugin.Metadata.EComic.Tests.csproj -c Release --no-build`
  (and the same for `SkyCD.Plugin.Metadata.EComic.Ui.Tests`). The repository has no solution file.

## License

[MIT](LICENSE). Bundled dependencies keep their own licenses; the notice of the `SkyCD.Media.Imaging` package
ships inside the plugin package as `SkyCD.Media.Imaging.NOTICE.txt`.