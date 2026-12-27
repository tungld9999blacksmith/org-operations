namespace HRM.Platform.Infrastructure.Ocr;

/// <summary>The "Ocr" section of the configuration.</summary>
public sealed class OcrOptions
{
    public const string SectionName = "Ocr";

    public OcrProvider Provider { get; init; } = OcrProvider.None;
}

public enum OcrProvider
{
    /// <summary>No engine: fields stay empty and are entered by hand.</summary>
    None,

    /// <summary>Made-up values for development and tests. Rejected in Production.</summary>
    Fake,

    // REPLACE LATER: add the real engine here (for example Http) and register its adapter in AddHrmOcr.
}
