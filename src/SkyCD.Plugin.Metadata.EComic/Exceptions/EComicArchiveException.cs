using System;

namespace SkyCD.Plugin.Metadata.EComic.Exceptions;

/// <summary>
/// Exception thrown when a source claims a comic extension but its archive container cannot be read.
/// </summary>
public abstract class EComicArchiveException : Exception
{
    private const string PredefinedMessage = "The comic archive could not be read.";

    protected EComicArchiveException()
        : base(PredefinedMessage)
    {
    }

    protected EComicArchiveException(string details)
        : base($"{PredefinedMessage} Details: {details}")
    {
    }

    protected EComicArchiveException(string details, Exception innerException)
        : base($"{PredefinedMessage} Details: {details}", innerException)
    {
    }
}
