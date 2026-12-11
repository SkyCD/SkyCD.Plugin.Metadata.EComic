namespace SkyCD.Plugin.Metadata.EComic.Exceptions;

public sealed class EComicNonSeekableSourceException()
    : EComicArchiveException("the source does not support seeking");
