using System;

namespace SkyCD.Plugin.Metadata.EComic.Exceptions;

public sealed class EComicUnreadableArchiveException(Exception innerException)
    : EComicArchiveException("the container is not a readable comic archive", innerException);
