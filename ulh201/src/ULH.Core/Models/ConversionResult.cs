using ULH.Core.Language;

namespace ULH.Core.Models;

public sealed record ConversionChange(int Start, int Length, string Original, string Replacement, string Rule);

public sealed record ConversionResult(
    string OriginalText,
    string ConvertedText,
    DetectedScript Script,
    LanguageDecision Decision,
    IReadOnlyList<ConversionChange> Changes,
    IReadOnlyList<string> Warnings)
{
    public bool HasChanges => Changes.Count > 0;
}
