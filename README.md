# eComic Metadata and Covers for SkyCD

Read comic titles, writers, and series details from [ComicInfo.xml](https://anansi-project.github.io/docs/comicinfo/intro), and use the first image as a cover.

## Install and use

In SkyCD 3, open **Options → Plugins → Browse**, search for **eComic Metadata and Covers**, and install it. Restart SkyCD, then scan your collection.

## Supported formats

[CBZ, CBR and CB7 comic archives](https://en.wikipedia.org/wiki/Comic_book_archive).

## Run the tests

With the .NET 10 SDK and read access to the SkyCD GitHub Packages NuGet source, run the following command.

    dotnet test tests/SkyCD.Plugin.Metadata.EComic.Tests/SkyCD.Plugin.Metadata.EComic.Tests.csproj -c Release

## License

[MIT](LICENSE). See the [original SkyCD notice](NOTICE-SkyCD-BSD-2-Clause.txt) for extracted code.
