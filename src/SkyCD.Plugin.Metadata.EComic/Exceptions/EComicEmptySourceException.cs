namespace SkyCD.Plugin.Metadata.EComic.Exceptions;

public sealed class EComicEmptySourceException()
    : EComicArchiveException("the source is empty");
